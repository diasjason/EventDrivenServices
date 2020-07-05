using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BWS.DealManagement.Event
{
    public class DealCreated : Infrastructure.Messaging.Event
    {
        public string contactId;

        public DealCreated(string id)
        {
            this.contactId = id;
        }
    }
}
