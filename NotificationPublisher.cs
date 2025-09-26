using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventDrivenNotifications
{
    public class NotificationPublisher
    {
       
        public event EventHandler<NewCategoryEventArgs> NewCategoryEvent;
        public void PublishNotification(string category)
        {
            if(string.IsNullOrWhiteSpace(category)) 
                return;

            NewCategoryEventArgs notification = new NewCategoryEventArgs(category);

            OnNotificationPublished(notification);
        }

        protected virtual void OnNotificationPublished(NewCategoryEventArgs notification)
        {
            NewCategoryEvent?.Invoke(this, notification);
        }
    }
}
