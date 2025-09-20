using Microsoft.AspNetCore.Mvc;
using ApiServiciosAngular.Models;

namespace ApiServiciosAngular.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ServiciosController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        public ServiciosController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpGet("Servicios")]
        public List<Servicios> ObtenerListaProductos()
        {
            // Lista de productos "mock" sin BD
            return new List<Servicios>
            {
                new Servicios { id = 1, Nombre = "DesarrolloSoftware", Descripcion = "Servicio de desarrollo de software a medida y con las mejores practicas modernas:\r\n\r\nAplicaciones empresariales en .NET Core, Java, \r\nPython, \r\netc.\r\n\r\nSistemas internos (ERP, CRM, inventarios, facturación).\r\n\r\nIntegración con APIs \r\n\r\nservicios de terceros.", Precio = 1200, ImagenBase64 = ConvertirImagen("desarrollosoftware.jpg") },
                new Servicios { id = 2, Nombre = "Diseñopaginasweb", Descripcion = "Desarrollo de sitios web a la medida.\r\n\r\nSitios corporativos y portales web.\r\nE-commerce.\r\nAplicaciones web progresivas (PWA).", Precio = 350, ImagenBase64 = ConvertirImagen("Diseñopagweb.jpg") },
                new Servicios { id = 3, Nombre = "DesarrolloMovil", Descripcion = "Desarrollo movil a la medida, software interoperable y \r\nseguro\r\n\r\nApps nativas (iOS y Android).\r\nApps híbridas (Flutter, React Native, MAUI).", Precio = 800, ImagenBase64 = ConvertirImagen("DesarrolloMovil.png") },
                new Servicios { id = 4, Nombre = "ConsultaTecnologia", Descripcion = "Arquitectura de software.\r\nMigración de sistemas a la nube.\r\nAsesoría en transformación digital.", Precio = 250, ImagenBase64 = ConvertirImagen("ConsultoriaTecnologica.jpg") },
                new Servicios { id = 5, Nombre = "Outsourcing", Descripcion = "Provisión de desarrolladores o equipos completos a \r\nempresas.\r\nDesarrollo bajo modalidad ágil (Scrum, Kanban).", Precio = 180, ImagenBase64 = ConvertirImagen("outsorcing.png") },
                new Servicios { id = 6, Nombre = "ServiciosCloud", Descripcion = "Implementación y administración en Azure, AWS, \r\nGoogle Cloud.\r\nContenedores y microservicios (Docker, Kubernetes).\r\nBackup y recuperación de datos.", Precio = 1500, ImagenBase64 = ConvertirImagen("Cloudservices.jpg") },
                new Servicios { id = 7, Nombre = "Ciberseguridad", Descripcion = "Implementación y administración en Azure, AWS, \r\nGoogle Cloud.\r\nContenedores y microservicios (Docker, Kubernetes).\r\nBackup y recuperación de datos", Precio = 2100, ImagenBase64 = ConvertirImagen("ciberseguridad.png") },
                new Servicios { id = 8, Nombre = "SoporteMttoSoftware", Descripcion = "Actualización de sistemas legacy.\r\nMonitoreo y soporte técnico 24/7.\r\nCorrección de bugs y optimización de rendimiento.", Precio = 700, ImagenBase64 = ConvertirImagen("Soporteymantenimientosoftware.jpg") },
                new Servicios { id = 9, Nombre = "BasesDatos", Descripcion = "Diseño y optimización en SQL Server, MySQL, \r\nPostgreSQL, MongoDB.\r\nMigración y replicación de datos.\r\nBI y analítica de datos (Power BI, Tableau).", Precio = 1100, ImagenBase64 = ConvertirImagen("Basesdedatos.png") },
                new Servicios { id = 10,Nombre = "IA", Descripcion = "RPA (automatización de procesos).\r\nMachine Learning / IA para predicciones.\r\nChatbots y asistentes virtuales.", Precio = 400, ImagenBase64 = ConvertirImagen("inteligenciaartificial.jpg") }
            };            
        }

        
        [HttpGet("producto/{id}")]
        public IActionResult ObtenerProducto(int id)
        {
            var productos = ObtenerListaProductos();
            var producto = productos.FirstOrDefault(p => p.id == id);

            if (producto == null)
                return NotFound(new { mensaje = "Producto no encontrado" });

            return Ok(producto);
        }

        private string ConvertirImagen(string nombreImagen)
        {
            var ruta = Path.Combine(_env.ContentRootPath, "wwwroot", "imagenes", nombreImagen);
            if (!System.IO.File.Exists(ruta))
                return string.Empty;

            var bytes = System.IO.File.ReadAllBytes(ruta);
            return Convert.ToBase64String(bytes);
        }
    }
}
