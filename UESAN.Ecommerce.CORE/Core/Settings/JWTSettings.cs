using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UESAN.Ecommerce.CORE.Core.Settings
{
   public class JWTSettings
    {
        public string SecretKey { get; set; }
        public String Issuer { get; set; }
        public String Audience { get; set; }
        public double DurationInMinutes { get; set; } 
        }
}
