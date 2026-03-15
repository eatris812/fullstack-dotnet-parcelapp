using Microsoft.AspNetCore.Mvc;
using FrontendWeb.Models;
using System.Text.Json;


namespace FrontendWeb.Controllers
{
    public class BoxesController : Controller
    {
        private readonly HttpClient httpClient;

        public BoxesController(HttpClient httpClientCon)
        {
            httpClient = httpClientCon;
            httpClient.BaseAddress = new Uri("http://localhost:5015/");
        }

        private string GetTokenFromCookies()
        {
            return Request.Cookies["authToken"];
        }

        private HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string url, object content = null)
        {
            var token = GetTokenFromCookies();
            var request = new HttpRequestMessage(method, url);

            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            if (content != null)
            {
                var jsonData = JsonSerializer.Serialize(content);
                request.Content = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            }

            return request;
        }

        private async Task<IActionResult> HandleHttpResponse(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                string errorMessage = "An error occurred while processing your request.";
                if (response.Content != null)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var errorDetails = JsonSerializer.Deserialize<string>(errorContent);
                        if (!string.IsNullOrEmpty(errorDetails))
                        {
                            errorMessage = errorDetails;
                        }
                    }
                    catch
                    {
                        errorMessage = errorContent;
                    }
                }

                TempData["ErrorMessage"] = errorMessage;
                return View("Index", new List<BoxViewModel>());
            }

            return null;
        }

        [HttpPost]
        public IActionResult Search(int searchId)
        {
            TempData["SearchId"] = searchId;
            return RedirectToAction("Index"); 
        }

        public async Task<IActionResult> Index()
        {
            int userRole;

            if (HttpContext.Items["UserRole"] != null)
            {
                userRole = (int)HttpContext.Items["UserRole"];
            }
            else
            {
                userRole = -1;
            }


            if (userRole == -1)
            {
                return Redirect("/Account/Login");
            }

            IEnumerable<BoxViewModel> boxes = new List<BoxViewModel>();

            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                int? searchId;

                if (TempData["SearchId"] is int value)
                {
                    searchId = value;
                }
                else
                {
                    searchId = null;
                }

                ViewBag.SearchId = searchId;

                string url;

                if (searchId.HasValue)
                {
                    url = $"api/Boxes/{searchId.Value}";
                }
                else
                {
                    url = "api/Boxes";
                }

                var request = CreateAuthorizedRequest(HttpMethod.Get, url);
                var response = await httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var errorResult = await HandleHttpResponse(response);
                    return errorResult ?? View(boxes);
                }

                if (searchId.HasValue)
                {
                    var box = JsonSerializer.Deserialize<BoxViewModel>(content, options);
                    if (box != null)
                    {
                        boxes = new List<BoxViewModel> { box };
                    }
                    else
                    {
                        boxes = new List<BoxViewModel>();
                    }

                }
                else
                {
                    boxes = JsonSerializer.Deserialize<List<BoxViewModel>>(content, options);

                    if (boxes == null)
                    {
                        boxes = new List<BoxViewModel>();
                    }

                }

                ViewBag.UserRole = userRole;
                TempData.Remove("SearchId");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "There's been an unforeseen error.";
            }

            return View(boxes);
        }

        [HttpPost]
        public async Task<IActionResult> Create(BoxViewModel model)
        {
            try
            {
                var request = CreateAuthorizedRequest(HttpMethod.Post, "api/Boxes", model);
                var response = await httpClient.SendAsync(request);
                var result = await HandleHttpResponse(response);
                return result ?? RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred while creating the box.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, [FromForm] BoxViewModel model)
        {
            try
            {
                var payload = new
                {
                    name = model.Name,
                    latitude = model.Latitude,
                    longitude = model.Longitude
                };

                var request = CreateAuthorizedRequest(HttpMethod.Put, $"api/Boxes/{id}", payload);
                var response = await httpClient.SendAsync(request);
                var result = await HandleHttpResponse(response);
                return result ?? RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred while updating the box.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var request = CreateAuthorizedRequest(HttpMethod.Delete, $"api/Boxes/{id}");
                var response = await httpClient.SendAsync(request);
                var result = await HandleHttpResponse(response);
                return result ?? RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred while deleting the box.";
            }

            return RedirectToAction("Index");
        }
    }

}