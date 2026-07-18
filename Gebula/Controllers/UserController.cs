using Gebula.Data.IRepositories;
using Gebula.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Gebula.WebApi.Controllers;

[ApiController]
[Route("[controller]")]

public class UserController : ControllerBase
{
    IRepository<User> repository;
    public UserController(IRepository<User> repo)
    {
        repository = repo;

    }
    [HttpPost("Create")]
    public async Task<IActionResult> Post([FromBody] User user)
    {
        await repository.CreateAsync(user);
        return Ok(user);
    }
    [HttpGet("GetAll")]
    public async Task<IEnumerable<User>> SelectAll()
    {
        return await repository.GetAllAsync().ToListAsync();
    }

    [HttpGet("get-by-id/{id}")]
    public async Task<User> SelectById(Guid id)
    {
        var user = await repository.GetByIdAsync(id);
        return user;
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Put([FromBody] User user)
    {
        user.UpdatedAt = DateTime.UtcNow;
        await repository.UpdateAsync(user);
        return Ok(user);
    }
    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await repository.DeleteAsync(id);
        if (result)
        {
            return Ok();

        }
        else
        {
            return NotFound();
        }
    }

}