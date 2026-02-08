using Day1.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Day1.Controllers
{
    [Route("api/[controller]/")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        ITItContext db;
        
        public UsersController(ITItContext db)
        {
            this.db = db;
        }

        [HttpGet("{id}")]
        public User GetUserById(int id)
        {
            return db.Users.Find(id);
        }
    }
}
