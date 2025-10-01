using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telemedicine
{
    public sealed class LoginResult
    {
        public bool Success { get; set; }
        public string Token { get; set; } = "";
    }
}
