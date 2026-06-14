using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs.UserDtos;
using TaskManagementAPI.Services;


namespace TaskManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

[HttpGet]
public async Task<ActionResult<IEnumerable<UserDto>>> Get()
{
    var users = await _userService.GetAllAsync();

    return Ok(users);
}

[HttpGet("{id:int}")]
public async Task<ActionResult<UserDto>> Get(int id)
{
    var user = await _userService.GetByIdAsync(id);

    if (user == null)
        return NotFound();

    return Ok(user);
}

[HttpPost]
public async Task<ActionResult<UserDto>> Post(CreateUserDto dto)
{
    var user = await _userService.CreateAsync(dto);

    return CreatedAtAction(
        nameof(Get),
        new { id = user.Id },
        user);
}

[HttpPut("{id:int}")]
public async Task<IActionResult> Put(
    int id,
    UpdateUserDto dto)
{
    var updated = await _userService.UpdateAsync(id, dto);

    if (!updated)
        return NotFound();

    return NoContent();
}

[HttpPatch("{id:int}/deactivate")]
public async Task<IActionResult> Deactivate(int id)
{
    var deactivated = await _userService.DeactivateAsync(id);

    if (!deactivated)
        return NotFound();

    return NoContent();
}

[HttpDelete("{id:int}")]
public async Task<IActionResult> Delete(int id)
{
    var deleted = await _userService.DeleteAsync(id);

    if (!deleted)
        return NotFound();

    return NoContent();
}

    }
}   
