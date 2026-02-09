using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace jwtApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController : ControllerBase
    {
        [Authorize]
        [HttpGet()]
        public IActionResult Test()
        {
            //verificar os claims do usuário autenticado
            var claim = HttpContext?.User;

            return Ok(new
            {
                mensagem = "Acesso autorizado",
            });
        }
    }
}
