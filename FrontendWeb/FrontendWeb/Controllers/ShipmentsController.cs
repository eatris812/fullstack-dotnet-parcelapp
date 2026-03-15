using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using FrontendWeb.Models;

namespace FrontendWeb.Controllers
{
    public class ShipmentsController : Controller
    {
        private readonly HttpClient httpClient;

        public ShipmentsController(HttpClient httpClientCon)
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
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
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
                

            IEnumerable<ShipmentViewModel> shipments = new List<ShipmentViewModel>();
            List<ShipmentStatsViewModel> stats = new List<ShipmentStatsViewModel>();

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

                string url;

                if (searchId.HasValue)
                {
                    url = $"api/Shipments/{searchId.Value}";
                }
                else
                {
                    url = "api/Shipments";
                }

                var request = CreateAuthorizedRequest(HttpMethod.Get, url);
                var response = await httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return await HandleHttpResponse(response);
                }

                if (searchId.HasValue)
                {
                    var shipment = JsonSerializer.Deserialize<ShipmentViewModel>(content, options);
                    if (shipment != null)
                    {
                        shipments = new List<ShipmentViewModel> { shipment };
                    }
                    else
                    {
                        shipments = new List<ShipmentViewModel>();
                    }
                }
                else
                {
                    shipments = JsonSerializer.Deserialize<List<ShipmentViewModel>>(content, options);

                    if (shipments == null)
                    {
                        shipments = new List<ShipmentViewModel>();
                    }
                }

                var statsRequest = CreateAuthorizedRequest(HttpMethod.Get, "api/Shipments/stats/last-month");
                var statsResponse = await httpClient.SendAsync(statsRequest);
                if (statsResponse.IsSuccessStatusCode)
                {
                    var statsContent = await statsResponse.Content.ReadAsStringAsync();
                    stats = JsonSerializer.Deserialize<List<ShipmentStatsViewModel>>(statsContent, options);

                    if (stats == null)
                    {
                        stats = new List<ShipmentStatsViewModel>();
                    }
                }

                var combinedViewModel = new ShipmentCombinedViewModel
                {
                    Shipments = shipments.ToList(),
                    StatsData = stats
                };

                ViewBag.UserRole = userRole;
                ViewBag.SearchId = searchId;

                return View(combinedViewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred.";
            }

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(ShipmentViewModel model)
        {
            try
            {
                var payload = new
                {
                    lockerId = model.LockerId,
                    customerEmail = model.CustomerEmail,
                    type = model.Type,
                    price = model.Price
                };

                var request = CreateAuthorizedRequest(HttpMethod.Post, "api/Shipments", payload);
                var response = await httpClient.SendAsync(request);
                return await HandleHttpResponse(response);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred during shipment creation.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, [FromForm] ShipmentViewModel model)
        {
            try
            {
                var payload = new
                {
                    lockerId = model.LockerId,
                    customerEmail = model.CustomerEmail,
                    type = model.Type,
                    price = model.Price
                };

                var request = CreateAuthorizedRequest(HttpMethod.Put, $"api/Shipments/{id}", payload);
                var response = await httpClient.SendAsync(request);
                return await HandleHttpResponse(response);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred during shipment update.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var request = CreateAuthorizedRequest(HttpMethod.Delete, $"api/Shipments/{id}");
                var response = await httpClient.SendAsync(request);
                return await HandleHttpResponse(response);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred during shipment deletion.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> PickUp(int id)
        {
            try
            {
                var request = CreateAuthorizedRequest(HttpMethod.Post, $"api/Shipments/pickup/{id}");
                var response = await httpClient.SendAsync(request);
                return await HandleHttpResponse(response);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred during shipment pickup.";
            }

            return RedirectToAction("Index");
        }
    }



}