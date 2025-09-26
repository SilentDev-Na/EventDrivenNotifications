using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventDrivenNotifications
{
    public class User
    {
        public int userID {  get; set; }
        public string userName { get; set; }
        public HashSet<string> Interests { get; set; }
    }
}
