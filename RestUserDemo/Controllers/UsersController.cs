using Microsoft.AspNetCore.Mvc;
using RestUserDemo.Models;
using RestUserDemo.Repositories;

namespace RestUserDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserRepository _repo;

    public UsersController(UserRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_repo.GetAll());

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var user = _repo.Get(id);
        if (user == null) return NotFound("User not found");
        return Ok(user);
    }

    [HttpPost]
    public IActionResult Create(User user)
    {
        if (string.IsNullOrEmpty(user.NationalCode))
            return BadRequest("National code is required");

        var created = _repo.Create(user);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, User user)
    {
        user.Id = id;
        var updated = _repo.Update(user);
        if (updated == null) return NotFound("User not found");
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var success = _repo.Delete(id);
        if (!success) return NotFound("User not found");
        return Ok(new { Success = true });
    }
}
