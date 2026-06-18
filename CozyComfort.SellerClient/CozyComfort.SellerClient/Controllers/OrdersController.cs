using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using CozyComfort.SellerClient.Models;

namespace CozyComfort.SellerClient.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IHttpClientFactory httpClientFactory;

        public OrdersController(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadBlankets();
            return View(new CreateOrderViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderViewModel model)
        {
            if (model.Qty <= 0)
            {
                ViewBag.Error = "Quantity must be greater than 0.";
                await LoadBlankets();
                return View(model);
            }

            if (model.BlanketId <= 0)
            {
                ViewBag.Error = "Please select a blanket.";
                await LoadBlankets();
                return View(model);
            }

            var sellerApi = httpClientFactory.CreateClient("SellerApi");

            var body = new
            {
                sellerId = model.SellerId,
                blanketId = model.BlanketId,
                qty = model.Qty,
                distributorId = model.DistributorId
            };

            try
            {
                var response = await sellerApi.PostAsJsonAsync("api/CustomerOrders", body);

                if (!response.IsSuccessStatusCode)
                {
                    var apiMsg = await response.Content.ReadAsStringAsync();
                    ViewBag.Error = $"Order failed: {apiMsg}";
                    await LoadBlankets();
                    return View(model);
                }

                var result = await response.Content.ReadFromJsonAsync<OrderResultViewModel>();
                return View("Result", result);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Cannot connect to SellerApi. Please start SellerApi. " +
                                $"(Error: {ex.Message})";
                await LoadBlankets();
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> History()
        {
            var sellerApi = httpClientFactory.CreateClient("SellerApi");

            try
            {
                var orders = await sellerApi
                    .GetFromJsonAsync<List<CustomerOrderHistoryViewModel>>("api/CustomerOrders")
                    ?? new List<CustomerOrderHistoryViewModel>();

                return View(orders);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Cannot load order history. Please start SellerApi. " +
                                $"(Error: {ex.Message})";
                return View(new List<CustomerOrderHistoryViewModel>());
            }
        }

        private async Task LoadBlankets()
        {
            var manufacturer = httpClientFactory.CreateClient("ManufacturerApi");

            try
            {
                var blankets = await manufacturer
                    .GetFromJsonAsync<List<BlanketViewModel>>("api/Blankets")
                    ?? new List<BlanketViewModel>();

                ViewBag.Blankets = blankets;
            }
            catch (Exception ex)
            {
                ViewBag.Blankets = new List<BlanketViewModel>();
                ViewBag.Error = "Cannot load blankets. Please start ManufacturerApi. " +
                                $"(Error: {ex.Message})";
            }
        }
    }
}
