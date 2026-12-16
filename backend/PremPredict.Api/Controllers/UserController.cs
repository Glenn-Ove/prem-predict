using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PremPredict.Api.Data;
using PremPredict.Api.Dtos;
using PremPredict.Api.Services;

namespace PremPredict.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IUserService _userService;

        public UsersController(AppDbContext context, IUserService userService)
        {
            _context = context;
            _userService = userService;
        }

        // GET: api/users
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            {
                return Ok(await _userService.GetUsers());
            }
        }

        // GET: api/users/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserById(id);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        // POST: api/users
        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDto dto)
        {
            var result = await _userService.CreateUser(dto);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            var user = result.Data!;

            return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
        }

        // PUT: api/users/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserDto dto)
        {
            var user = await _userService.UpdateUser(id, dto);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        // DELETE: api/users/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteUser(id);

            if (!result.Success)
            {
                return NotFound();
            }

            return Ok(result.Data);
        }
    }
}