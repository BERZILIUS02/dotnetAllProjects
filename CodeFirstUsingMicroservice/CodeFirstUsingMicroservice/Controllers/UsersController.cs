using CodeFirstUsingMicroservice.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodeFirstUsingMicroservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly Models.UserDbContext _userDbcontext;
        public UsersController(Models.UserDbContext userDbcontext)
        {
            _userDbcontext = userDbcontext;
        }
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = _userDbcontext.Users.ToList();
            return Ok(users);
        }
        [HttpPost]
        public IActionResult AddUser(Models.User user)
        {
            _userDbcontext.Users.Add(user);
            _userDbcontext.SaveChanges();
            return Ok("User Added Successfully");
        }
        //[HttpPut]

        //public IActionResult UpdateUser(Models.User user) 
        //{
        //    var existingUser = _userDbcontext.Users.Find(user.Id);
        //    if (existingUser == null)
        //    {
        //        return NotFound("User not found");
        //    }
        //    existingUser.Id = user.Id;
        //    existingUser.FullName = user.FullName;
        //    existingUser.Email = user.Email;
        //    existingUser.Password = user.Password;
        //    _userDbcontext.SaveChanges();
        //    return Ok("Update successfully");
        //}
        //[HttpDelete]
        //public IActionResult DeleteUser(int id) 
        //{
        //    var user = _userDbcontext.Users.Find(id);
        //    if (user == null)
        //    {
        //        return NotFound("User not found");
        //    }
        //    _userDbcontext.Users.Remove(user);
        //    _userDbcontext.SaveChanges();
        //    return Ok("Delete successfully");
        //}




    }
}
