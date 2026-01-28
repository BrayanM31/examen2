using Microsoft.AspNetCore.Mvc;
using ApiCliente.Models;
using Consul;
using System.Text.Json;

namespace ApiCliente.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly IConsulClient _consul;
        private readonly IHttpClientFactory _httpClientFactory;

        public ClienteController(IConsulClient consul, IHttpClientFactory httpClientFactory)
        {
            _consul = consul;
            _httpClientFactory = httpClientFactory;
        }

        // 🔥 Lista en memoria (como pidió el ingeniero)
        private static List<Cliente> _clientes = new List<Cliente>
        {
            new Cliente { Id = 1, Cedula = "1234567890", Nombre = "Juan", Apellido = "Pérez", Telefono = "0999999999" },
            new Cliente { Id = 2, Cedula = "0987654321", Nombre = "María", Apellido = "González", Telefono = "0988888888" },
            new Cliente { Id = 3, Cedula = "1122334455", Nombre = "Carlos", Apellido = "Rodríguez", Telefono = "0977777777" }
        };

        // GET: api/Cliente
        [HttpGet]
        public ActionResult<IEnumerable<Cliente>> GetClientes()
        {
            return Ok(_clientes);
        }

        // GET: api/Cliente/5
        [HttpGet("{id}")]
        public ActionResult<Cliente> GetCliente(int id)
        {
            var cliente = _clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return Ok(cliente);
        }

        // 🚀 NUEVO: GET: api/Cliente/1/vehiculo
        // Este endpoint consume el servicio de vehículos a través de Consul
        [HttpGet("{id}/vehiculo")]
        public async Task<ActionResult> GetClienteConVehiculo(int id)
        {
            // 1. Buscar el cliente
            var cliente = _clientes.FirstOrDefault(c => c.Id == id);
            if (cliente == null)
            {
                return NotFound(new { mensaje = "Cliente no encontrado" });
            }

            try
            {
                // 2. Consultar a Consul para encontrar el servicio de vehículos
                var services = await _consul.Health.Service("vehiculo-service", tag: null, passingOnly: true);
                
                if (services.Response.Length == 0)
                {
                    return StatusCode(503, new { mensaje = "Servicio de vehículos no disponible" });
                }

                var service = services.Response.First();

                // 3. Construir la URL del servicio de vehículos
                var url = $"http://{service.Service.Address}:{service.Service.Port}/api/vehiculo/{id}";

                // 4. Hacer la petición HTTP al servicio de vehículos
                var httpClient = _httpClientFactory.CreateClient();
                var response = await httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var vehiculoJson = await response.Content.ReadAsStringAsync();
                    var vehiculo = JsonSerializer.Deserialize<JsonElement>(vehiculoJson);

                    // 5. Retornar cliente + vehículo
                    return Ok(new
                    {
                        cliente = new
                        {
                            cliente.Id,
                            cliente.Cedula,
                            cliente.Nombre,
                            cliente.Apellido,
                            cliente.Telefono
                        },
                        vehiculo
                    });
                }
                else
                {
                    return Ok(new
                    {
                        cliente = new
                        {
                            cliente.Id,
                            cliente.Cedula,
                            cliente.Nombre,
                            cliente.Apellido,
                            cliente.Telefono
                        },
                        vehiculo = "No encontrado"
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al consultar servicio de vehículos", error = ex.Message });
            }
        }

        // POST: api/Cliente
        [HttpPost]
        public ActionResult<Cliente> PostCliente(Cliente cliente)
        {
            cliente.Id = _clientes.Count > 0 ? _clientes.Max(c => c.Id) + 1 : 1;
            _clientes.Add(cliente);

            return CreatedAtAction(nameof(GetCliente), new { id = cliente.Id }, cliente);
        }

        // PUT: api/Cliente/5
        [HttpPut("{id}")]
        public IActionResult PutCliente(int id, Cliente cliente)
        {
            var existingCliente = _clientes.FirstOrDefault(c => c.Id == id);

            if (existingCliente == null)
            {
                return NotFound();
            }

            existingCliente.Cedula = cliente.Cedula;
            existingCliente.Nombre = cliente.Nombre;
            existingCliente.Apellido = cliente.Apellido;
            existingCliente.Telefono = cliente.Telefono;

            return NoContent();
        }

        // DELETE: api/Cliente/5
        [HttpDelete("{id}")]
        public IActionResult DeleteCliente(int id)
        {
            var cliente = _clientes.FirstOrDefault(c => c.Id == id);
            
            if (cliente == null)
            {
                return NotFound();
            }

            _clientes.Remove(cliente);

            return NoContent();
        }
    }
}