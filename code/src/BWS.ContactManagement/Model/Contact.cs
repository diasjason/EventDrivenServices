using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BWS.ContactManagement.Model
{
    public class Contact
    {
        public string ContactId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string TelephoneNumber { get; set; }
        public string EmailAddress { get; set; }
    }
}
