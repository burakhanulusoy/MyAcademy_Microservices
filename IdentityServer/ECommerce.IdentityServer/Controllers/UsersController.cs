using ECommerce.IdentityServer.DTOs;
using ECommerce.IdentityServer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ECommerce.IdentityServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {


        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpPost("register")]
         public async Task<IActionResult> Register(RegisterDto dto)
        {

            var user = new ApplicationUser
            {

                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                UserName = dto.UserName


            };

            var result = await _userManager.CreateAsync(user,dto.Password);


            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);


            }

            return Ok("kullancıı basarıyla kaydedildi");






        }
    
    
    
    
    
    
    
    
    
    
    
    }
}
