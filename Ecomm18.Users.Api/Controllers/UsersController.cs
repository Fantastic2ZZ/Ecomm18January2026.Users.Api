using Ecomm18.Users.Core.Dto;
using Ecomm18.Users.Core.ServiceContracts;
using Ecomm18.Users.Core.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Ecomm18.Users.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class UsersController(IUsersService usersService) : ControllerBase
{
    // GET: api/<UsersController>
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await usersService.GetAllAsync();
        return Ok(users);
    }

    [HttpGet("search")]
    public async Task<IActionResult> GetUsersByCondition([FromQuery]UserFilters userFilters)
    {
        var users = await usersService.GetAllByConditionAsync(userFilters);
        return Ok(users);
    }

    // GET api/<UsersController>/5
    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetUserById(Guid userId)
    {
        var user = await usersService.GetByIdAsync(userId);
        return Ok(user);
    }

    // GET api/<UsersController>/5
    [HttpGet("login")]
    public async Task<IActionResult> GetUserById([FromQuery] string email, string password)
    {
        var user = await usersService.LoginAsync(email, password);
        return Ok(user);
    }

    // POST api/<UsersController>
    [HttpPost]
    public async Task<IActionResult> AddUser(AddUserReq addUserReq)
    {
        var addedUser = await usersService.AddAsync(addUserReq);
        return Ok(addedUser);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(AddUserReq addUserReq)
    {
        var addedUser = await usersService.RegisterAsync(addUserReq);
        return Ok(addedUser);
    }

    // PUT api/<UsersController>/5
    [HttpPut]
    public async Task<IActionResult> UpateUser(UpdateUserReq updateUser)
    {
        var addedUser = await usersService.UpdateAsync(updateUser);
        return Ok(addedUser);
    }

    // DELETE api/<UsersController>/5
    [HttpDelete("{userId:guid}")]
    public async Task<IActionResult> DeleteUser(Guid userId)
    {
        var deletedResult = await usersService.DeleteAsync(userId);
        return Ok($"User with id {userId} has been deleted successfully");
    }
}
