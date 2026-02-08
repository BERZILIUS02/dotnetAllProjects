using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiSwaggwer.Models;

namespace WebApiSwaggwer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserDbContext _Dbcontext;
        public UserController(UserDbContext Dbcontext)
        {
            _Dbcontext = Dbcontext;
        }
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = _Dbcontext.Users.ToList();
            return Ok(users);
        }
        [HttpPost]
        public IActionResult AddUser(User user)
        {
            _Dbcontext.Users.Add(user);
            _Dbcontext.SaveChanges();
            return Ok("User Added Successfully");
        }
        [HttpPut]
        public IActionResult EditUser(User user) {
            var existingUser = _Dbcontext.Users.Find(user.Id);
            if (existingUser == null)
            {
                return NotFound("User not found");
            }
            existingUser.FullName = user.FullName;
            existingUser.Email = user.Email;
            existingUser.Password = user.Password;
            _Dbcontext.SaveChanges();
            return Ok("User Updated Successfully");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = _Dbcontext.Users.Find(id);
            if (user == null)
            {
                return NotFound("User not found");
            }
            _Dbcontext.Users.Remove(user);
            _Dbcontext.SaveChanges();
            return Ok("User Deleted Successfully");
        }
    }
}