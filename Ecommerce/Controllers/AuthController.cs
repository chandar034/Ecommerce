
using AutoMapper;
using BCrypt.Net;
using Ecommerce.Data;
using Ecommerce.DTOs.UserDTOs;
using Ecommerce.Model;
using Ecommerce.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly EcommerceDataContext _dbContext;
        private readonly jwtService _jwtService;
        private readonly IMapper _mapping;

        public AuthController(EcommerceDataContext dbContext, jwtService jwtService, IMapper mapping)
        {
            _dbContext = dbContext;
            _jwtService = jwtService;
            _mapping = mapping;
        }

        [HttpPost("lgin")]
        public async Task<ActionResult> login()
        {
            return Ok("login-success");
        }


        [HttpPost("Register")]
        public async Task<ActionResult> Regester([FromBody] RegisterationRequestDTOs dto)
        {

            var existingUser = await _dbContext.Users.FirstOrDefaultAsync(user => user.Email == dto.Email);
            if (existingUser != null)
            {
                return BadRequest(new { message = "User already exits" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest("data is invalid error");
            }

            if (dto == null)
            {
                return BadRequest("user can`t be null");
            }
            // use hashing for secure password 
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);


            var validateRoleIds = await _dbContext.Roles
                .Where(r => dto.Roleids.Contains(r.RoleId))
                .Select(r => r.RoleId)
                .ToListAsync();
    
            if (validateRoleIds.Count != dto.Roleids.Count)
            {
                return BadRequest("invalid role id ");
            }
            //creating use Mapping with ReadUserDTO folder 

            var user = _mapping.Map<User>(dto);
            user.Password = hashedPassword;
            user.UserRoles = validateRoleIds.Select(rid => new UserRole { RoleId = rid }).ToList();
            
            var userToSend = _mapping.Map<ReadUserDTO>(user);


            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();


            // authentication here generate token
            var token = _jwtService.GenerateToken(dto);

            return Ok(new
            {
                token = token,
                message = "User registered successfully",
                user = userToSend
            });
           
        }

        [Authorize]
        [HttpGet("GetUsers")]

        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {

            var users = await _dbContext.Users
                .Include(ur => ur.UserRoles)
                .ThenInclude(ur => ur.Role)
               .Select(u => new ReadUserDTO
               {
                   UserName = u.UserName,
                   UserId = u.UserId,
                   Email = u.Email,
                   Roles = u.UserRoles.Select(r => r.Role.RoleName).ToList()
               }).ToListAsync();
            return Ok(users);

        }

    }
}


   

    