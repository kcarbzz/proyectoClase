using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using UESAN.Ecommerce.CORE.Core.Interfaces;
using UESAN.Ecommerce.CORE.Core.DTOs;

namespace UESAN.Ecommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Autentica al usuario y devuelve UserDTO con Token (si lo genera el servicio).
        /// Request utiliza el DTO `UserSignInDTO`.
        /// </summary>
        [HttpPost("signin")]
        public async Task<IActionResult> SignIn([FromBody] UserSignInDTO request)
        {
            if (request == null)
                return BadRequest(new { message = "Cuerpo de la petición vacío." });

            if (string.IsNullOrWhiteSpace(request.email) || string.IsNullOrWhiteSpace(request.password))
                return BadRequest(new { message = "Email y contraseña son requeridos." });

            var user = await _userService.SignIn(request.email, request.password);
            if (user == null)
                return Unauthorized(new { message = "Credenciales inválidas." });

            return Ok(user);
        }

        /// <summary>
        /// Registra un nuevo usuario.
        /// </summary>
        [HttpPost("signup")]
        public async Task<IActionResult> SignUp([FromBody] UserCreateDTO userCreateDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = await _userService.SignUp(userCreateDTO);
            if (id <= 0)
                return BadRequest(new { message = "No se pudo crear el usuario." });

            // Devuelve 201 Created con el id generado
            return Created(string.Empty, new { id });
        }
    }
}