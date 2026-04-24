using Microsoft.AspNetCore.Mvc;
using UserManagementApi.Data;
using UserManagementApi.Models;

namespace UserManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(UserStore userStore) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        return Ok(userStore.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        var user = userStore.GetById(id);
        if (user is null)
        {
            return NotFound(new { message = $"User with ID {id} not found." });
        }

        return Ok(user);
    }

    [HttpPost]
    public ActionResult<User> Create([FromBody] User user)
    {
        if (userStore.GetAll().Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
        {
            ModelState.AddModelError(nameof(user.Email), "Email is already in use.");
            return ValidationProblem(ModelState);
        }

        var created = userStore.Add(user);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] User user)
    {
        if (userStore.GetAll().Any(u => u.Id != id && u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
        {
            ModelState.AddModelError(nameof(user.Email), "Email is already in use by another user.");
            return ValidationProblem(ModelState);
        }

        var updated = userStore.Update(id, user);
        if (!updated)
        {
            return NotFound(new { message = $"User with ID {id} not found." });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = userStore.Delete(id);
        if (!deleted)
        {
            return NotFound(new { message = $"User with ID {id} not found." });
        }

        return NoContent();
    }
}
