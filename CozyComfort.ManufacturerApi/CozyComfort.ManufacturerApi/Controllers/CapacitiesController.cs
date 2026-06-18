using Microsoft.AspNetCore.Mvc;
using CozyComfort.ManufacturerApi.Data;
using CozyComfort.ManufacturerApi.Model;

namespace CozyComfort.ManufacturerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CapacitiesController : ControllerBase
    {
        private readonly AppDbContext db;
        public CapacitiesController(AppDbContext db) { this.db = db; }

        [HttpGet]
        public ActionResult GetAll() => Ok(db.Capacities.ToList());

        [HttpPost]
        public ActionResult Add(ProductionCapacity cap)
        {
            db.Capacities.Add(cap);
            db.SaveChanges();
            return Ok(cap);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var cap = db.Capacities.Find(id);
            if (cap == null) return NotFound("Capacity not found.");

            db.Capacities.Remove(cap);
            db.SaveChanges();
            return Ok("Capacity deleted successfully.");
        }
    }
}
