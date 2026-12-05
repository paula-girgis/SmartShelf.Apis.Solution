using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{


        public class User : IdentityUser
    {

        public string? ProfilePicture { get; set; }
            public Boolean IsAdmin { get; set; }

            public ICollection<Review> Reviews { get; set; } = new List<Review>();
            public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
            public ICollection<History> History { get; set; } = new List<History>();
            public ICollection<UserCategory> SelectedCategories { get; set; } = new List<UserCategory>();
        }


}
