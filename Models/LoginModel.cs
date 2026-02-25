using Microsoft.AspNetCore.Mvc;

namespace Task_Manager.Models
{
    public class LoginModel 
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
