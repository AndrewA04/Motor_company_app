using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCar.AppData
{
       
        public sealed class CurrentUser
        {
            private static readonly Lazy<CurrentUser> _instance =
                new Lazy<CurrentUser>(() => new CurrentUser());

            public static CurrentUser Instance => _instance.Value;

            private CurrentUser() { }

            public string Name { get; set; }
            public string Surname { get; set; }
            public int userID { get; set; }
            public int roleID { get; set; }
          

            public void Clear()
            {
                Name = null;
                userID = 0;
                roleID = 0;
               
            }
        }
    }


