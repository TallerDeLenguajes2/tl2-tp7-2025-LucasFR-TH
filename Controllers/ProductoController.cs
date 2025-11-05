using Microsoft.AspNetCore.Mvc;
using repositorioProducto;
using espacioProductos;

namespace TP7WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly ProductoRepository _productoRepository;

        public ProductoController(ProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        // GET /api/Producto
        [HttpGet]
        public IActionResult GetAll()
        {
            var productos = _productoRepository.GetAll();
            return Ok(productos);
        }

        // GET /api/Producto/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var producto = _productoRepository.GetById(id);
            if (producto == null) return NotFound();
            return Ok(producto);
        }

        // POST /api/Producto
        [HttpPost]
        public IActionResult Create([FromBody] Producto producto)
        {
            var created = _productoRepository.Create(producto);
            return CreatedAtAction(nameof(GetById), new { id = created.idProducto }, created);
        }

        // PUT /api/Producto/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Producto producto)
        {
            var existing = _productoRepository.GetById(id);
            if (existing == null) return NotFound();
            _productoRepository.Update(id, producto);
            return NoContent();
        }

        // DELETE /api/Producto/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _productoRepository.GetById(id);
            if (existing == null) return NotFound();
            _productoRepository.Delete(id);
            return NoContent();
        }
    }
}