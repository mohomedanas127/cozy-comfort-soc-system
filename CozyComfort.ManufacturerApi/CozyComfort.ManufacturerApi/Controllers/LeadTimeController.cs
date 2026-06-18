using Microsoft.AspNetCore.Mvc;
using CozyComfort.ManufacturerApi.Data;

namespace CozyComfort.ManufacturerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeadTimeController : ControllerBase
    {
        private readonly AppDbContext db;
        public LeadTimeController(AppDbContext db) { this.db = db; }

        // GET: api/LeadTime/1?qty=50
        [HttpGet("{blanketId}")]
        public ActionResult<int> GetLeadTime(int blanketId, int qty)
        {
            var stock = db.Stocks.FirstOrDefault(s => s.BlanketId == blanketId);
            var cap = db.Capacities.FirstOrDefault(c => c.BlanketId == blanketId);

            int available = stock?.Quantity ?? 0;
            if (available >= qty) return Ok(1);

            int daily = cap?.DailyCapacity ?? 10;
            int baseDays = cap?.BaseLeadTimeDays ?? 2;

            int missing = qty - available;
            int extraDays = (int)Math.Ceiling(missing / (double)daily);

            return Ok(baseDays + extraDays);
        }
    }
}
