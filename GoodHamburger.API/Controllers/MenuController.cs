using Microsoft.AspNetCore.Mvc;
using GoodHamburguer.API.Services;

namespace GoodHamburguer.API.Controllers
{
    //Informando ao ASP.NET que é uma classe de controlador de API
    [ApiController]
    [Route("[controller]")]
    public class MenuController : ControllerBase
    {
        //Injeção do MenuService pelo .NET
        private readonly MenuService _menuService;
           
        public MenuController(MenuService menuService)
        {
            _menuService = menuService;
        }

        //GET /menu para retornar os itens do cardápio
        [HttpGet]
        public IActionResult GetMenu()
        {
            var items = _menuService.GetAllItems();
            return Ok(items);
        }
    }
}