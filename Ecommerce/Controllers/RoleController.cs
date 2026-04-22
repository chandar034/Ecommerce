using Ecommerce.Data;
using Ecommerce.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly EcommerceDataContext _context;
        public RoleController(EcommerceDataContext context)
        {
            _context = context;
        }
        [HttpGet]
        public ActionResult GetAll()
        {
            var roles = _context.Roles.ToList();
            return Ok(roles);
        }
    
        [HttpPost]
        public ActionResult create([FromBody] Role role) 
        {
            if (role == null)
            {
                return BadRequest(); 

            }
            Role roleToupdate = new Role { RoleName = role.RoleName};
            _context.Roles.Add(roleToupdate);
            _context.SaveChanges();
            return Ok("Yes add Successfully");
        }

    }
        
        
}