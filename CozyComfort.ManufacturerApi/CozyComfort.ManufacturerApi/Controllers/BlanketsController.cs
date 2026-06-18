using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using CozyComfort.ManufacturerApi.Data;
using CozyComfort.ManufacturerApi.DTO;
using CozyComfort.ManufacturerApi.Model;

namespace CozyComfort.ManufacturerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlanketsController : ControllerBase
    {
        private readonly AppDbContext db;
        private readonly IMapper mapper;

        public BlanketsController(AppDbContext db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        [HttpGet]
        public ActionResult<List<BlanketReadDTO>> GetAll()
        {
            var list = db.Blankets.ToList();
            return Ok(mapper.Map<List<BlanketReadDTO>>(list));
        }

        [HttpGet("{id}")]
        public ActionResult<BlanketReadDTO> GetById(int id)
        {
            var model = db.Blankets.Find(id);
            if (model == null) return NotFound("Blanket not found.");
            return Ok(mapper.Map<BlanketReadDTO>(model));
        }

        [HttpPost]
        public ActionResult Create(BlanketWriteDTO dto)
        {
            var model = mapper.Map<BlanketModel>(dto);
            db.Blankets.Add(model);
            db.SaveChanges();
            return Ok(mapper.Map<BlanketReadDTO>(model));
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, BlanketWriteDTO dto)
        {
            var existing = db.Blankets.Find(id);
            if (existing == null) return NotFound("Blanket not found.");

            existing.ModelName = dto.ModelName;
            existing.Material = dto.Material;
            existing.Size = dto.Size;
            existing.Price = dto.Price;

            db.SaveChanges();
            return Ok("Blanket updated successfully.");
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var model = db.Blankets.Find(id);
            if (model == null) return NotFound("Blanket not found.");

            db.Blankets.Remove(model);
            db.SaveChanges();
            return Ok("Blanket deleted successfully.");
        }
    }
}
