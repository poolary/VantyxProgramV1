using ECommerce.Dto.Request;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controller
{
    [ApiController]
    [Route("api/v1/developer/")]
    public class DeveloperController(DeveloperRegisterService developerService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> RegisterComoUmDev([FromBody] DeveloperEntityRequestDto dto)
        => await developerService.CreateDeveloperAsync(dto);
    }
}
