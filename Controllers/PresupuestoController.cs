using Microsoft.AspNetCore.Mvc;
using repositorioPresupuesto;
using repositorioProducto;
using espacioPresupuestos;
using espacioPresupuestoDetalle;
using espacioProductos;

namespace TP7WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PresupuestoController : ControllerBase
    {
        private readonly PresupuestosRepository _presupuestosRepository;
        private readonly ProductoRepository _productoRepository;

        public PresupuestoController(PresupuestosRepository presupuestosRepository, ProductoRepository productoRepository)
        {
            _presupuestosRepository = presupuestosRepository;
            _productoRepository = productoRepository;
        }

        // GET /api/Presupuesto
        [HttpGet]
        public IActionResult GetAll()
        {
            var presupuestos = _presupuestosRepository.GetAll();
            return Ok(presupuestos);
        }

        // GET /api/Presupuesto/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var presupuesto = _presupuestosRepository.GetById(id);
            if (presupuesto == null) return NotFound();
            return Ok(presupuesto);
        }

        // POST /api/Presupuesto
        [HttpPost]
        public IActionResult Create([FromBody] Presupuesto presupuesto)
        {
            var created = _presupuestosRepository.Create(presupuesto);
            return CreatedAtAction(nameof(GetById), new { id = created.idPresupuesto }, created);
        }

        // POST /api/Presupuesto/{id}/ProductoDetalle
        public class AddProductoDto { public int idProducto { get; set; } public int cantidad { get; set; } }

        [HttpPost("{id}/ProductoDetalle")]
        public IActionResult AddProducto(int id, [FromBody] AddProductoDto dto)
        {
            var presupuesto = _presupuestosRepository.GetById(id);
            if (presupuesto == null) return NotFound("Presupuesto no encontrado");

            var producto = _productoRepository.GetById(dto.idProducto);
            if (producto == null) return NotFound("Producto no encontrado");

            if (dto.cantidad <= 0) return BadRequest("La cantidad debe ser mayor a 0");

            _presupuestosRepository.AddProducto(id, dto.idProducto, dto.cantidad);

            var updated = _presupuestosRepository.GetById(id);
            return Ok(updated);
        }

        // DELETE /api/Presupuesto/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _presupuestosRepository.GetById(id);
            if (existing == null) return NotFound();
            _presupuestosRepository.Delete(id);
            return NoContent();
        }
    }
}
