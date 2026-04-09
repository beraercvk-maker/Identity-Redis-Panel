using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Identity;

namespace Identity.Entities
{
    public class AppUser : IdentityUser<int>
    {
        // Ekstra özellikler ekleyebilirsiniz, örneğin:
        public string ImagePath{ get; set; }
        public string Gender { get; set; }
    }
}