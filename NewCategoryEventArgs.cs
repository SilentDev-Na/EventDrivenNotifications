using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventDrivenNotifications
{
    public class NewCategoryEventArgs : EventArgs
    {
        public string Category { get; set; }
       
        public NewCategoryEventArgs(string category)
        {
            this.Category = category;
        }
    }
}
