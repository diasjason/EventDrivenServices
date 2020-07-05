using Microsoft.Extensions.Hosting;
using Newtonsoft.Json.Linq;
using Infrastructure.Messaging;
using BWS.NotificationService.Events;
using BWS.NotificationService.Model;
using BWS.NotificationService.NotificationChannels;
using BWS.NotificationService.Repositories;
using Serilog;
using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BWS.NotificationService
{
    public class NotificationManager : IHostedService, IMessageHandlerCallback
    {
        IMessageHandler _messageHandler;
        INotificationRepository _repo;
        IEmailNotifier _emailNotifier;

        public NotificationManager(IMessageHandler messageHandler, INotificationRepository repo, IEmailNotifier emailNotifier)
        {
            _messageHandler = messageHandler;
            _repo = repo;
            _emailNotifier = emailNotifier;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _messageHandler.Start(this);
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _messageHandler.Stop();
            return Task.CompletedTask;
        }

        public async Task<bool> HandleMessageAsync(string messageType, string message)
        {
            try
            {
                JObject messageObject = MessageSerializer.Deserialize(message);
                switch (messageType)
                {
                    case "ContactRegistered":
                        await HandleAsync(messageObject.ToObject<ContactRegistered>());
                        break;
                    case "DealCreated":
                        await HandleAsync(messageObject.ToObject<DealCreated>());
                        break;
                    case "DayHasPassed":
                        await HandleAsync(messageObject.ToObject<DayHasPassed>());
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error while handling {messageType} event.");
            }

            return true;
        }

        private async Task HandleAsync(DayHasPassed dhp)
        {
            DateTime today = DateTime.Now;

            // build notification body
            StringBuilder body = new StringBuilder();
            body.AppendLine($"Dear BWS User,\n");
            body.AppendLine(
                $"We would like to remind you that you have a followup task for today\n");
            body.AppendLine($"Greetings,\n");
            body.AppendLine($"The Mercury crew");

            Log.Information("Sent notification to: {CustomerName}", "User");

            // send notification
            await _emailNotifier.SendEmailAsync(
                "User@email.com", "noreply@BWS.nl", "Notifications", body.ToString());
        }

        private async Task HandleAsync(ContactRegistered cr)
        {
            Customer customer = new Customer
            {
                CustomerId = cr.ContactId,
                Name = cr.Name,
                TelephoneNumber = "",
                EmailAddress = cr.EmailAddress
            };

            Log.Information("Register customer: {Id}, {Name}, {TelephoneNumber}, {Email}", 
                customer.CustomerId, customer.Name, customer.TelephoneNumber, customer.EmailAddress);

            await _repo.RegisterCustomerAsync(customer);
        }

        private async Task HandleAsync(DealCreated dhp)
        {
            DateTime today = DateTime.Now;

            // build notification body
            string customerId = dhp.contactId;
            Customer customer = await _repo.GetCustomerAsync(customerId);
            StringBuilder body = new StringBuilder();
            body.AppendLine($"Dear {customer.Name},\n");
            body.AppendLine(
                $"We would like to remind you that you have a new deal created please vist bws for more information\n");
            body.AppendLine($"Greetings,\n");
            body.AppendLine($"The Mercury crew");

            Log.Information("Sent notification to: {CustomerName}", customer.Name);

            // send notification
            await _emailNotifier.SendEmailAsync(
                customer.EmailAddress, "noreply@BWS.nl", "New Deal", body.ToString());
            
        }
    }
}