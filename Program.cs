using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

using static System.Console;

namespace EventDrivenNotifications
{
    internal class Program
    {

        /// <summary>
        /// Initializes and returns a set of predefined users, 
        /// each with a unique ID, name, and a collection of category interests.
        /// </summary>
        private static HashSet<User> InitializeUsers()
        {
            HashSet<User> users = new HashSet<User>()
        {
           new User  { userID = 1,  userName = "Ali",     Interests = new HashSet<string>{ "Electronics", "Books" } },
           new User  { userID = 33,  userName = "Dunia",     Interests = new HashSet<string>{ "Electronics", "Books" } },
           new User  { userID = 22,  userName = "Sami",     Interests = new HashSet<string>{ "Electronics", "Books" } },
            new User { userID = 2,  userName = "Mona",    Interests = new HashSet<string>{ "Clothes", "Books" } },
            new User { userID = 3,  userName = "Khaled",  Interests = new HashSet<string>{ "Electronics", "Sports" } },
            new User { userID = 4,  userName = "Sara",    Interests = new HashSet<string>{ "Sports", "Travel" } },
            new User { userID = 5,  userName = "Hassan",  Interests = new HashSet<string>{ "Movies", "Books" } },
            new User { userID = 6,  userName = "Lina",    Interests = new HashSet<string>{ "Electronics", "Photography" } },
            new User { userID = 7,  userName = "Omar",    Interests = new HashSet<string>{ "Travel", "Sports" } },
            new User { userID = 8,  userName = "Rania",   Interests = new HashSet<string>{ "Clothes", "Movies" } },
            new User { userID = 9,  userName = "Mahmoud", Interests = new HashSet<string>{ "Gaming", "Books" } },
            new User { userID = 10, userName = "Noor",    Interests = new HashSet<string>{ "Electronics", "Gaming" } }
        };

            return users;
        }

        /// <summary>
        /// Demo method: lets each user choose whether to subscribe to the "Books" category.
        /// This method is only for testing or demonstration purposes.
        /// </summary>
        static void RunUserSubscriptionChoice()
        {

            NotificationPublisher publisher = new NotificationPublisher();
            HashSet<User> users = InitializeUsers();
            HashSet<int> alreadyNotified = new HashSet<int>() { 5 };

            var targetUsers = GetTargetUsersForCategory(users, "Books", alreadyNotified);

            foreach (var user in users.Where(u => targetUsers.Contains(u.userID)))
            {
                Console.WriteLine($"Hi {user.userName}, would you like to subscribe to category 'Books'? (y/n)");
                var input = Console.ReadLine();
                if (input?.Trim().ToLower() == "y")
                {
                    var sub = new NotificationSubscriber(user);
                    sub.Subscribe(publisher);
                    Console.WriteLine($"{user.userName} subscribed!");
                }
            }

            // نشر الإشعار بعد اختيار المستخدمين
            publisher.PublishNotification("Books");
        }

        /// <summary>
        /// Entry point of the program.
        /// Initializes the publisher and users, filters the target users based on the new category 
        /// and already-notified list, subscribes them to the publisher, 
        /// and triggers a notification event.
        /// </summary>
        static void Main(string[] args)
        {
            // For Demo
            //RunUserSubscriptionChoice();

            // Create the publisher that will raise the notification event
            NotificationPublisher publisher = new NotificationPublisher();

            // Load all users from predefined seed data
            HashSet<User> users = InitializeUsers();

            // IDs of users who have already been notified about this category
            HashSet<int> alreadyNotified = new HashSet<int>() { 9 };

            // The new category that triggered the notification process
            string newCategory = "Books";

            // Find users who are interested in the new category and not yet notified
            HashSet<int> targetUsers = GetTargetUsersForCategory(users, newCategory, alreadyNotified);

            // Store the subscribers keyed by their userID for easy access
            Dictionary<int, NotificationSubscriber> subscribers = new Dictionary<int, NotificationSubscriber>();

            // Subscribe only target users to the publisher
            foreach (var user in users.Where(u => targetUsers.Contains(u.userID)))
            {

                var sub = new NotificationSubscriber(user);
                sub.Subscribe(publisher);
                subscribers.Add(user.userID, sub);

            }



            // Trigger the notification event to all subscribers
            publisher.PublishNotification(newCategory);

            // End of process
            WriteLine("\nDone");
            ReadKey();
        }

        /// <summary>
        /// Returns a set of user IDs that are interested in the specified category 
        /// and have not been notified yet.
        /// </summary>
        /// <param name="users">All available users.</param>
        /// <param name="newCategory">The category of the new notification.</param>
        /// <param name="alreadyNotified">Set of user IDs that have already been notified.</param>
        /// <returns>A HashSet of user IDs who match the category and are not yet notified.</returns>
        private static HashSet<int> GetTargetUsersForCategory(HashSet<User> users, string newCategory, HashSet<int> alreadyNotified)
        {
            HashSet<int> targetUsers = new HashSet<int>(
                users.Where(u => u.Interests.Contains(newCategory)).Select(u => u.userID)
                );

            targetUsers.ExceptWith(alreadyNotified);

            return targetUsers;
        }
    }
}
