using Microsoft.AspNetCore.Mvc;
using CozyComfort.DistributorApi.Data;
using CozyComfort.DistributorApi.Model;
using CozyComfort.DistributorApi.Services;

namespace CozyComfort.DistributorApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext db;
        private readonly ManufacturerClient manufacturerClient;

        public OrdersController(AppDbContext db, ManufacturerClient manufacturerClient)
        {
            this.db = db;
            this.manufacturerClient = manufacturerClient;
        }

        [HttpPost]
        public async Task<ActionResult> Create(CreateDistributorOrderDTO dto)
        {
            if (dto.Qty <= 0)
                return BadRequest("Quantity must be greater than 0.");

            
            var order = new DistributorOrder
            {
                DistributorId = dto.DistributorId,
                SellerId = dto.SellerId,
                BlanketId = dto.BlanketId,
                Qty = dto.Qty
            };

            var stock = db.Stocks.FirstOrDefault(s =>
                s.DistributorId == dto.DistributorId &&
                s.BlanketId == dto.BlanketId);

            if (stock != null && stock.Quantity >= dto.Qty)
            {
                stock.Quantity -= dto.Qty;
                order.Status = "Confirmed";
                order.Eta = DateTime.Now.AddDays(2);
            }
            else
            {
                int leadTime = await manufacturerClient.GetLeadTime(dto.BlanketId, dto.Qty);
                order.Status = "Backordered";
                order.Eta = DateTime.Now.AddDays(leadTime);
            }

            db.Orders.Add(order);
            db.SaveChanges();

            return Ok(new
            {
                OrderId = order.Id,
                Status = order.Status,
                Eta = order.Eta,
                Message = order.Status == "Confirmed"
                    ? "Order confirmed from distributor stock."
                    : "Order backordered from manufacturer."
            });
        }

        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(db.Orders.OrderByDescending(o => o.Id).ToList());
        }
    }

    public class CreateDistributorOrderDTO
    {
        public int DistributorId { get; set; }
        public int SellerId { get; set; }
        public int BlanketId { get; set; }
        public int Qty { get; set; }
    }
}
