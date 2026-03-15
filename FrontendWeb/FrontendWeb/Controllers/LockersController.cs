using Microsoft.AspNetCore.Mvc;
using FrontendWeb.Models;
using System.Text.Json;


namespace FrontendWeb.Controllers
{
    public class LockersController : Controller
    {
        private readonly HttpClient httpClient;

        public LockersController(HttpClient httpClientCon)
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

            List<LockerViewModel> lockers = new();
            List<LockerHistory> historyData = new();
            int? searchId;

            if (TempData["SearchId"] is int value)
            {
                searchId = value;
            }
            else
            {
                searchId = null;
            }

            int? historyId;

            if (TempData["HistoryId"] is int value1)
            {
                historyId = value1;
            }
            else
            {
                historyId = null;
            }


            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                string url;

                if (searchId.HasValue)
                {
                    url = $"api/Lockers/{searchId.Value}";
                }
                else
                {
                    url = "api/Lockers";
                }
                var request = CreateAuthorizedRequest(HttpMethod.Get, url);
                var response = await httpClient.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return await HandleHttpResponse(response);

                if (searchId.HasValue)
                {
                    var locker = JsonSerializer.Deserialize<LockerViewModel>(content, options);

                    if (locker != null)
                    {
                        lockers = new List<LockerViewModel> { locker };
                    }
                    else
                    {
                        lockers = new List<LockerViewModel>();
                    }

                }
                else
                {
                    lockers = JsonSerializer.Deserialize<List<LockerViewModel>>(content, options);

                    if (lockers == null)
                    {
                        lockers = new List<LockerViewModel>();
                    }
                }

                if (historyId.HasValue)
                {
                    var historyRequest = CreateAuthorizedRequest(HttpMethod.Get, $"api/Lockers/state-history/{historyId}");
                    var historyResponse = await httpClient.SendAsync(historyRequest);

                    if (!historyResponse.IsSuccessStatusCode)
                        return await HandleHttpResponse(historyResponse);

                    var historyContent = await historyResponse.Content.ReadAsStringAsync();
                    historyData = JsonSerializer.Deserialize<List<LockerHistory>>(historyContent, options);

                    if (historyData == null)
                    {
                        historyData = new List<LockerHistory>();
                    }
                }
            }
            catch
            {
                TempData["ErrorMessage"] = "An unexpected error occurred.";
            }

            var viewModel = new LockerCombinedViewModel
            {
                Lockers = lockers,
                HistoryData = historyData,
                HistoryLockerId = historyId,
                SearchId = searchId,
                UserRole = userRole
            };

            return View(viewModel);
        }


        [HttpPost]
        public async Task<IActionResult> Create(LockerViewModel model)
        {
            try
            {
                var request = CreateAuthorizedRequest(HttpMethod.Post, "api/Lockers", model);
                var response = await httpClient.SendAsync(request);
                return await HandleHttpResponse(response);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred during locker creation.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, [FromForm] LockerViewModel model)
        {
            try
            {
                var payload = new {
                    boxId = model.BoxId,
                    state = model.State
                };

                var request = CreateAuthorizedRequest(HttpMethod.Put, $"api/Lockers/{id}", payload);
                var response = await httpClient.SendAsync(request);
                return await HandleHttpResponse(response);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred during locker update.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var request = CreateAuthorizedRequest(HttpMethod.Delete, $"api/Lockers/{id}");
                var response = await httpClient.SendAsync(request);
                return await HandleHttpResponse(response);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred during locker deletion.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ShowHistory(int historyId)
        {
            TempData["HistoryId"] = historyId;
            return RedirectToAction("Index");
        }
    }

}
