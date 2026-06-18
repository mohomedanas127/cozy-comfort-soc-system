using Microsoft.AspNetCore.Mvc;
using CozyComfort.SellerApi.Data;
using CozyComfort.SellerApi.DTO;
using CozyComfort.SellerApi.Model;
using CozyComfort.SellerApi.Services;

namespace CozyComfort.SellerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerOrdersController : ControllerBase
    {
        private readonly AppDbContext db;
        private readonly DistributorClient distributorClient;

        public CustomerOrdersController(AppDbContext db, DistributorClient distributorClient)
        {
            this.db = db;
            this.distributorClient = distributorClient;
        }

        [HttpPost]
        public async Task<ActionResult<CustomerOrderReadDTO>> Create(CreateCustomerOrderDTO dto)
        {
            if (dto.Qty <= 0)
                return BadRequest("Quantity must be greater than 0.");

            var order = new CustomerOrder
            {
                SellerId = dto.SellerId,
                BlanketId = dto.BlanketId,
                Qty = dto.Qty,
                Status = "Pending",
                Eta = DateTime.Now
            };

            db.CustomerOrders.Add(order);
            db.SaveChanges();

            var distBody = new CreateDistributorOrderDTO
            {
                DistributorId = dto.DistributorId,
                SellerId = dto.SellerId,
                BlanketId = dto.BlanketId,
                Qty = dto.Qty
            };

            var distResponse = await distributorClient.PlaceDistributorOrder(distBody);

            if (distResponse == null)
            {
                order.Status = "Failed";
                db.SaveChanges();
                return BadRequest("DistributorApi failed or not reachable.");
            }

            order.Status = distResponse.Status;
            order.Eta = distResponse.Eta;
            order.DistributorOrderId = distResponse.OrderId;
            db.SaveChanges();

            return Ok(new CustomerOrderReadDTO
            {
                OrderId = order.Id,
                Status = order.Status,
                Eta = order.Eta,
                DistributorOrderId = order.DistributorOrderId,
                Message = distResponse.Message
            });
        }

        [HttpGet("{id}")]
        public ActionResult GetById(int id)
        {
            var order = db.CustomerOrders.Find(id);
            if (order == null) return NotFound("Order not found.");
            return Ok(order);
        }

        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(db.CustomerOrders.OrderByDescending(o => o.Id).ToList());
        }
    }
}
