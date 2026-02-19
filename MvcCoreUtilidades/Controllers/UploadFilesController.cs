using Microsoft.AspNetCore.Mvc;

namespace MvcCoreUtilidades.Controllers
{
    public class UploadFilesController : Controller
    {
        private readonly IWebHostEnvironment env;
        public UploadFilesController(IWebHostEnvironment env)
        {
            this.env = env;
        }
        public IActionResult SubirFile()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SubirFile(IFormFile file)
        {
            //necesitamos es la ruta hacia la carpeta wwroot
            string rootFolder = env.WebRootPath;

            string fileName = file.FileName;
            //cuando pensamos en ficheros y sus rutas 
            //estamos pensando en algo parecido a esto: C:\Temp\file.txt
            //netcore no es de windows y esta ruta es de windows
            //las rutas de linux pueden ser dferrentes y macos
            //debemos crear rutas con herramientas de netcore: path
            string path = Path.Combine(rootFolder, "uploads", fileName);
            using (Stream stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            ViewData["Message"] = $"Archivo {fileName} subido correctamente a {path}";
            ViewData["FileName"] = fileName;
            return View();
        }
    }
}
