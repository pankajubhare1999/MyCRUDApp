using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserProject.Model;
using UserProject.UserData;

namespace UserProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserDbContext _userContext;

        public UserController(UserDbContext userDbContext)
        {
            _userContext = userDbContext;
        }

        // GET: api/User
        [HttpGet]
        public async Task<IActionResult> GetAllUser()
        {
            var users = await _userContext.userModels.ToListAsync();
            return Ok(users);
        }

        // GET: api/User/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSingleUser(int id)
        {
            var user = await _userContext.userModels.FindAsync(id);

            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        // POST: api/User
        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] UserModel user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _userContext.userModels.AddAsync(user);
            await _userContext.SaveChangesAsync();

            return Ok(user);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser([FromBody] UserModel user, int id)
        {
            var updateUser = await _userContext.userModels.FindAsync(id);

            if (updateUser == null)
            {
                return BadRequest("USer not exist");
            }
            else
            {
                updateUser.userName = user.userName;
                updateUser.userAge = user.userAge;
                updateUser.userGender = user.userGender;
                await _userContext.SaveChangesAsync();
                return Ok(updateUser);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> deleteUser(int id)
        {
            var delUser = await _userContext.userModels.FindAsync(id);
            if (delUser == null)
            {
                return BadRequest("User is not available");
            }
            else {
                _userContext.userModels.Remove(delUser);
                await _userContext.SaveChangesAsync();
                return Ok("User deleted successfully");
            }
               


        }

    }
}
