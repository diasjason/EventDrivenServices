using Infrastructure.Messaging;
using System;

namespace BWS.PropertyManagement.Events
{
    public class PropertyRegistered : Event
    {
        public readonly string PropertyId;
        public readonly string Name;
        public readonly string BldgSize;
        public PropertyRegistered(Guid messageId, string propertyId, string name, string bldgSize) : base(messageId)
        {
            PropertyId = propertyId;
            Name = name;
            BldgSize = bldgSize;
        }
    }
}
