using Microsoft.AspNetCore.Mvc;
using CozyComfort.DistributorApi.Data;
using CozyComfort.DistributorApi.Model;
using CozyComfort.DistributorApi.DTO;

namespace CozyComfort.DistributorApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StocksController : ControllerBase
    {
        private readonly AppDbContext db;

        public StocksController(AppDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(db.Stocks.ToList());
        }

        [HttpPost]
        public ActionResult AddStock(DistributorStockWriteDTO dto)
        {
            var stock = new DistributorStock
            {
                DistributorId = dto.DistributorId,
                BlanketId = dto.BlanketId,
                Quantity = dto.Quantity
            };

            db.Stocks.Add(stock);
            db.SaveChanges();

            return Ok(stock);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var stock = db.Stocks.Find(id);
            if (stock == null)
                return NotFound("Stock not found.");

            db.Stocks.Remove(stock);
            db.SaveChanges();

            return Ok("Stock deleted successfully.");
        }
    }
}
