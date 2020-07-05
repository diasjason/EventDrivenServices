using System;
using Infrastructure.Messaging;

namespace BWS.Deal.EventHandler.Events
{
    public class DealCreated : Event
    {
        public readonly Guid JobId;
        public readonly DateTime StartTime;
        public readonly DateTime EndTime;
        public readonly (string Id, string Name, string Email) ContactInfo;
        public readonly (string LicenseNumber, string Name, string BldgSize) PropertyInfo;
        public readonly string Description;

        public DealCreated(Guid messageId, Guid jobId, DateTime startTime, DateTime endTime,
            (string Id, string Name, string Email) contactInfo,
            (string PropertyId, string Name, string BldgSize) propertyInfo,
            string description) : base(messageId)
        {
            JobId = jobId;
            StartTime = startTime;
            EndTime = endTime;
            ContactInfo = contactInfo;
            PropertyInfo = propertyInfo;
            Description = description;
        }
    }
}