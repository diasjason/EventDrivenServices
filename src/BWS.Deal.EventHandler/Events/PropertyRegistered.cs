using System;
using Infrastructure.Messaging;

namespace BWS.Deal.EventHandler.Events
{
    public class PropertyRegistered : Event
    {
        public readonly string PropertyId;
        public readonly string Name;
        public readonly string BldgSize;

        public PropertyRegistered(Guid messageId, string propertyId, string name, string bldgSize) : 
            base(messageId)
        {
            PropertyId = propertyId;
            Name = name;
            BldgSize = bldgSize;
        }
    }
}
