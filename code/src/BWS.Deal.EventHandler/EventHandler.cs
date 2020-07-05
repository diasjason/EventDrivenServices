using System;
using System.Threading;
using System.Threading.Tasks;
using BWS.Deal.EventHandler.DataAccess;
using BWS.Deal.EventHandler.Events;
using BWS.Deal.EventHandler.Model;
using Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json.Linq;
using Serilog;

namespace BWS.Deal.EventHandler
{
    public class EventHandler : IHostedService, IMessageHandlerCallback
    {
        DealManagementDBContext _dbContext;
        IMessageHandler _messageHandler;

        public EventHandler(IMessageHandler messageHandler, DealManagementDBContext dbContext)
        {
            _messageHandler = messageHandler;
            _dbContext = dbContext;
        }

        public void Start()
        {
            _messageHandler.Start(this);
        }

        public void Stop()
        {
            _messageHandler.Stop();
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
            JObject messageObject = MessageSerializer.Deserialize(message);
            try
            {
                switch (messageType)
                {
                    case "ContactRegistered":
                        await HandleAsync(messageObject.ToObject<ContactRegistered>());
                        break;
                    case "PropertyRegistered":
                        await HandleAsync(messageObject.ToObject<PropertyRegistered>());
                        break;
                    //case "MaintenanceJobPlanned":
                    //    await HandleAsync(messageObject.ToObject<MaintenanceJobPlanned>());
                    //    break;
                    //case "MaintenanceJobFinished":
                    //    await HandleAsync(messageObject.ToObject<MaintenanceJobFinished>());
                    //    break;
                }
            }
            catch(Exception ex)
            {
                string messageId = messageObject.Property("MessageId") != null ? messageObject.Property("MessageId").Value<string>() : "[unknown]";
                Log.Error(ex, "Error while handling {MessageType} message with id {MessageId}.", messageType, messageId);
            }

            // always akcnowledge message - any errors need to be dealt with locally.
            return true; 
        }

        private async Task<bool> HandleAsync(PropertyRegistered e)
        {
            Log.Information("Register Property: {PropertyId}, {Name}, {BldgSize}", 
                e.PropertyId, e.Name, e.BldgSize);

            try
            {
                await _dbContext.Property.AddAsync(new Property
                {
                    PropertyId = e.PropertyId,
                    Name = e.Name,
                    BldgSize = e.BldgSize
                });
                await _dbContext.SaveChangesAsync();
            }
            catch(DbUpdateException)
            {
                Console.WriteLine($"Skipped adding vehicle with license number {e.PropertyId}.");
            }

            return true;
        }

        private async Task<bool> HandleAsync(ContactRegistered e)
        {
            Log.Information("Register Contact: {ContactId}, {Name}, {TelephoneNumber}", 
                e.ContactId, e.Name, e.EmailAddress);

            try
            {
                await _dbContext.Contact.AddAsync(new Contact
                {
                    ContactId = e.ContactId,
                    Name = e.Name,
                    Email = e.EmailAddress
                });
                await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                Log.Warning("Skipped adding customer with customer id {ContactId}.", e.ContactId);
            }

            return true; 
        }

        //private async Task<bool> HandleAsync(MaintenanceJobPlanned e)
        //{
        //    Log.Information("Register Maintenance Job: {JobId}, {StartTime}, {EndTime}, {ContactName}, {LicenseNumber}", 
        //        e.JobId, e.StartTime, e.EndTime, e.ContactInfo.Name, e.PropertyInfo.LicenseNumber);

        //    try
        //    {
        //        // determine customer
        //        Contact customer = await _dbContext.Contacts.FirstOrDefaultAsync(c => c.ContactId == e.ContactInfo.Id);
        //        if (customer == null)
        //        {
        //            customer = new Contact
        //            {
        //                ContactId = e.ContactInfo.Id,
        //                Name = e.ContactInfo.Name,
        //                TelephoneNumber = e.ContactInfo.TelephoneNumber
        //            };
        //        }

        //        // determine vehicle
        //        Property vehicle = await _dbContext.Propertys.FirstOrDefaultAsync(v => v.LicenseNumber == e.PropertyInfo.LicenseNumber);
        //        if (vehicle == null)
        //        {
        //            vehicle = new Property
        //            {
        //                LicenseNumber = e.PropertyInfo.LicenseNumber,
        //                Brand = e.PropertyInfo.Brand,
        //                Type = e.PropertyInfo.Type,
        //                OwnerId = customer.ContactId
        //            };
        //        }

        //        // insert maintetancejob
        //        await _dbContext.MaintenanceJobs.AddAsync(new MaintenanceJob
        //        {
        //            Id = e.JobId,
        //            StartTime = e.StartTime,
        //            EndTime = e.EndTime,
        //            Contact = customer,
        //            Property = vehicle,       
        //            WorkshopPlanningDate = e.StartTime.Date,
        //            Description = e.Description
        //        });
        //        await _dbContext.SaveChangesAsync();
        //    }
        //    catch (DbUpdateException)
        //    {
        //        Log.Warning("Skipped adding maintenance job with id {JobId}.", e.JobId);
        //    }

        //    return true;
        //}

        //private async Task<bool> HandleAsync(MaintenanceJobFinished e)
        //{
        //    Log.Information("Finish Maintenance job: {JobId}, {ActualStartTime}, {EndTime}",
        //        e.JobId, e.StartTime, e.EndTime);

        //    try
        //    {
        //        // insert maintetancejob
        //        var job = await _dbContext.MaintenanceJobs.FirstOrDefaultAsync(j => j.Id == e.JobId);
        //        job.ActualStartTime = e.StartTime;
        //        job.ActualEndTime = e.EndTime;
        //        job.Notes = e.Notes;
        //        await _dbContext.SaveChangesAsync();
        //    }
        //    catch (DbUpdateException)
        //    {
        //        Log.Warning("Skipped adding maintenance job with id {JobId}.", e.JobId);
        //    }

        //    return true;
        //}
    }
}
