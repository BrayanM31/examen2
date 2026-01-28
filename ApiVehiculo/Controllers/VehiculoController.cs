using Microsoft.AspNetCore.Mvc;
using ApiVehiculo.Models;

namespace ApiVehiculo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiculoController : ControllerBase
    {
        // 🔥 Lista en memoria (como pidió el ingeniero)
        private static List<Vehiculo> _vehiculos = new List<Vehiculo>
        {
            new Vehiculo { Id = 1, Placa = "ABC-1234", Provincia = "Pichincha" },
            new Vehiculo { Id = 2, Placa = "XYZ-5678", Provincia = "Guayas" },
            new Vehiculo { Id = 3, Placa = "DEF-9012", Provincia = "Azuay" }
        };

        // GET: api/Vehiculo
        [HttpGet]
        public ActionResult<IEnumerable<Vehiculo>> GetVehiculos()
        {
            return Ok(_vehiculos);
        }

        // GET: api/Vehiculo/5
        [HttpGet("{id}")]
        public ActionResult<Vehiculo> GetVehiculo(int id)
        {
            var vehiculo = _vehiculos.FirstOrDefault(v => v.Id == id);

            if (vehiculo == null)
            {
                return NotFound();
            }

            return Ok(vehiculo);
        }

        // POST: api/Vehiculo
        [HttpPost]
        public ActionResult<Vehiculo> PostVehiculo(Vehiculo vehiculo)
        {
            vehiculo.Id = _vehiculos.Count > 0 ? _vehiculos.Max(v => v.Id) + 1 : 1;
            _vehiculos.Add(vehiculo);

            return CreatedAtAction(nameof(GetVehiculo), new { id = vehiculo.Id }, vehiculo);
        }

        // PUT: api/Vehiculo/5
        [HttpPut("{id}")]
        public IActionResult PutVehiculo(int id, Vehiculo vehiculo)
        {
            var existingVehiculo = _vehiculos.FirstOrDefault(v => v.Id == id);

            if (existingVehiculo == null)
            {
                return NotFound();
            }

            existingVehiculo.Placa = vehiculo.Placa;
            existingVehiculo.Provincia = vehiculo.Provincia;

            return NoContent();
        }

        // DELETE: api/Vehiculo/5
        [HttpDelete("{id}")]
        public IActionResult DeleteVehiculo(int id)
        {
            var vehiculo = _vehiculos.FirstOrDefault(v => v.Id == id);
            
            if (vehiculo == null)
            {
                return NotFound();
            }

            _vehiculos.Remove(vehiculo);

            return NoContent();
        }
    }
}