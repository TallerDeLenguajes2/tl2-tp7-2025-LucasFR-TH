using Microsoft.AspNetCore.Mvc;
using repositorioProducto;

namespace TP7WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]

    public class ProductoController : ControllerBase
    {
        private ProductoRepository _productoRepository;

        public ProductoController()
        {
            _productoRepository = new ProductoRepository();
        }

        [HttpGet("productos")]
        public IActionResult GetAll()
        {
            var productos = _productoRepository.GetAll();
            return Ok(productos);
        }
    }
}