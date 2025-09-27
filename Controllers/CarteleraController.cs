using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExamenFinalAPI.Data;
using ExamenFinalAPI.Models;

namespace ExamenFinalAPI.Controllers
{
    [Route("api/cartelera")] // Ruta personalizada como pide el examen
    [ApiController]
    public class CarteleraController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CarteleraController(ApplicationDbContext context)
        {
            _context = context;
        }

        // SERIE I: POST /api/cartelera
        [HttpPost]
        public async Task<IActionResult> PostPelicula([FromBody] Pelicula pelicula)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new RespuestaAPI { codError = "400", msgRespuesta = "Error de solicitud o datos inválidos (Bad Request)." });
            }

            var peliculaExistente = await _context.Peliculas.FindAsync(pelicula.imdbID);
            if (peliculaExistente != null)
            {
                return BadRequest(new RespuestaAPI { codError = "400", msgRespuesta = "Ya existe una película con ese imdbID." });
            }

            try
            {
                _context.Peliculas.Add(pelicula);
                await _context.SaveChangesAsync();
                return Ok(new RespuestaAPI { codError = "200", msgRespuesta = "Registro Insertado" });
            }
            catch (Exception)
            {
                return StatusCode(500, new RespuestaAPI { codError = "500", msgRespuesta = "Error interno del servidor." });
            }
        }

        // SERIE II: PUT /api/cartelera?imdbID=xxxxx
        [HttpPut]
        public async Task<IActionResult> PutPelicula([FromQuery] string imdbID, [FromBody] Pelicula pelicula)
        {
            if (imdbID != pelicula.imdbID)
            {
                return BadRequest(new RespuestaAPI { codError = "400", msgRespuesta = "El imdbID de la URL no coincide con el del cuerpo de la solicitud." });
            }

            var peliculaExistente = await _context.Peliculas.FindAsync(imdbID);
            if (peliculaExistente == null)
            {
                return NotFound(new RespuestaAPI { codError = "404", msgRespuesta = "Registro no encontrado." });
            }

            _context.Entry(peliculaExistente).CurrentValues.SetValues(pelicula);

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new RespuestaAPI { codError = "200", msgRespuesta = "Registro actualizado correctamente." });
            }
            catch (Exception)
            {
                return StatusCode(500, new RespuestaAPI { codError = "500", msgRespuesta = "Error interno del servidor." });
            }
        }

        // SERIE III: GET /api/cartelera
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pelicula>>> GetPeliculas()
        {
            return await _context.Peliculas.ToListAsync();
        }
    }
}