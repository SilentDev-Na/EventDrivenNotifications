using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventDrivenNotifications
{

    /// <summary>
    /// Represents a subscriber that listens to category-notification events
    /// and prints a message when a matching notification is published.
    /// </summary>
    public class NotificationSubscriber
    {
        /// <summary>
        /// The user who owns this subscription.
        /// </summary>
        private User user { get; }

        /// <summary>
        /// Initializes a new subscriber instance for the specified user.
        /// </summary>
        /// <param name="user">The user who will receive notifications.</param>
        public NotificationSubscriber(User user) => this.user = user;

        /// <summary>
        /// Subscribes this user to the publisher's NewCategoryEvent.
        /// Once subscribed, HandleNotification will be invoked whenever
        /// the publisher announces a new category.
        /// </summary>
        /// <param name="publisher">The notification publisher to subscribe to.</param>
        public void Subscribe(NotificationPublisher publisher) =>  publisher.NewCategoryEvent += HandleNotification;

        /// <summary>
        /// Unsubscribes this user from the publisher's NewCategoryEvent
        /// so no further notifications are received.
        /// </summary>
        /// <param name="publisher">The notification publisher to unsubscribe from.</param>
        public void unSubscribe(NotificationPublisher publisher) => publisher.NewCategoryEvent -= HandleNotification;

        /// <summary>
        /// Event handler invoked when a new category notification is published.
        /// Prints a personalized message for the user.
        /// </summary>
        /// <param name="sender">The event source (publisher).</param>
        /// <param name="newCategory">The event data containing the new category name.</param>
        public void HandleNotification(object sender,NewCategoryEventArgs newCategory)
        {
           // Console.WriteLine($"{user.userName,-20} new {newCategory.Category,-15} products are waiting for you!");
            Console.WriteLine($"{user.userName,-7} | Discover our latest {newCategory.Category,10} collection!");
        }
    }
}
