using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using System.Reflection;

namespace BackendApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiDescriptionController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetApiDescription()
        {
            var assembly = Assembly.GetExecutingAssembly();

            var controllersInfo = assembly.GetTypes().Where(type => IsController(type)).Select(controllerType => new {
                    Controller = controllerType.Name,
                    Endpoints = GetControllerMethods(controllerType)
                });

            return Ok(controllersInfo);
        }

        private bool IsController(Type type)
        {
            return typeof(ControllerBase).IsAssignableFrom(type) && !type.IsAbstract;
        }

        private object GetControllerMethods(Type controllerType)
        {
            return controllerType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly).Where(method => HasHttpMethodAttribute(method)).Select(method => {
                    var producesAttr = method.GetCustomAttributes<ProducesResponseTypeAttribute>().FirstOrDefault();
                    Type responseType;

                    if (producesAttr != null && producesAttr.Type != null)
                    {
                        responseType = producesAttr.Type;
                    }
                    else
                    {
                        responseType = UnwrapReturnType(method.ReturnType);
                    }


                string returnTypeName;
                object returnProperties;

                if (responseType != null)
                {
                    returnTypeName = responseType.Name;

                    if (IsComplexType(responseType))
                    {
                        returnProperties = responseType.GetProperties().Select(p => new
                        {
                            Name = p.Name,
                            Type = p.PropertyType.Name
                        });
                    }
                    else
                    {
                        returnProperties = null;
                    }
                }
                else
                {
                    returnTypeName = "void";
                    returnProperties = null;
                }

                return new
                {
                    Method = method.Name,
                    HttpMethod = GetHttpMethod(method),
                    Route = GetRoute(method),
                    Parameters = GetMethodParameters(method),
                    ReturnType = returnTypeName,
                    ReturnProperties = returnProperties
                };

            });
        }


        private Type UnwrapReturnType(Type returnType)
        {

            if (returnType.IsGenericType && returnType.GetGenericTypeDefinition() == typeof(Task<>))
            {
                returnType = returnType.GetGenericArguments().First();
            }

            if (returnType.IsGenericType && returnType.GetGenericTypeDefinition() == typeof(ActionResult<>))
            {
                return returnType.GetGenericArguments().First();
            }

            return returnType;
        }


        private bool IsComplexType(Type type)
        {
            return !type.IsPrimitive && type != typeof(string) && type.Namespace != null && !type.Namespace.StartsWith("System");
        }


        private bool HasHttpMethodAttribute(MethodInfo method)
        {
            return method.GetCustomAttributes<HttpMethodAttribute>().Any();
        }

        private string GetHttpMethod(MethodInfo method)
        {
            return method.GetCustomAttributes<HttpMethodAttribute>().FirstOrDefault()?.GetType().Name.Replace("Attribute", "");
        }

        private string GetRoute(MethodInfo method)
        {
            var routeAttr = method.GetCustomAttribute<RouteAttribute>();
            string route;

            if (routeAttr != null && !string.IsNullOrEmpty(routeAttr.Template))
            {
                route = routeAttr.Template;
            }
            else
            {
                route = $"[controller]/{method.Name.ToLower()}";
            }

            return route;

        }

        private object GetMethodParameters(MethodInfo method)
        {
            return method.GetParameters().Select(p => new {Name = p.Name, Type = p.ParameterType.Name });
        }
    }
}
