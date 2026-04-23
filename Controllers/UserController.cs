using MyCrudApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace MyCrudApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserServices _service;
    public UserController(IUserServices service)
    {
        _service = service;
    }

    [HttpGet("GetAllUsers")]
    public async Task<IActionResult> GetAllUsers()
    {
        var result = await _service.GetAllUsers();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetbyId(int id)
    {
        var result = await _service.GetUserById(id);
        return Ok(result);
    }

}
