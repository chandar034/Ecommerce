using Ecommerce.Model;
using System.ComponentModel.DataAnnotations;
namespace Ecommerce.DTOs.UserDTOs
{
    public class ReadUserDTO
    {

        public int UserId { get; set; }

        public string UserName { get; set; } = String.Empty;

        public string Email { get; set; } = String.Empty;


        public string RoleName { get; set; }     = String.Empty;
        
        public List<String>? Roles { get; set; } 
    }
    }

