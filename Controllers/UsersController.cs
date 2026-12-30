using Microsoft.AspNetCore.Mvc;
using UserManagementApi.Models;
using UserManagementApi.Services;

namespace UserManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController: ControllerBase
{
    private readonly IUserService _userService;
    public UsersController(IUserService userService)
    {
        _userService=userService;
    }
    [HttpGet]
    public IEnumerable<User> GetAll()
    {
        return _userService.GetAll();
    }
    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        var user=_userService.GetById(id);
        if (user is null)
        {
            return NotFound();
        }
        else
        {
            return Ok(user);
        }
    }
    [HttpPost]
    public ActionResult<User> Create([FromBody] User user)
    {
        var createdUser=_userService.Create(user);
        return CreatedAtAction(nameof(GetById),new {id=createdUser.Id},createdUser);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] User user)
    {
        if (!_userService.Update(id, user))
        {
            return NotFound();
        }
    
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!_userService.Delete(id))
        {
            return NotFound();
        }
    
        return NoContent();
    }
}

