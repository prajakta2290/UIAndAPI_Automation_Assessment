using System;
using System.Collections.Generic;
using System.Text;

namespace UIAndAPI_Automation.API.Models
{
    internal class AuthRequest
    {
        public string username { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;
    }
}