

using Microsoft.AspNetCore.Identity;

namespace Entities
{
    public class AppRole : IdentityRole<int>
    {
        public DateTime CreatedDate { get; set; }
    }
}