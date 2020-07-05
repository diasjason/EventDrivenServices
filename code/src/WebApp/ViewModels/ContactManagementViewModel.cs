using System.Collections.Generic;
using WebApp.Models;

namespace WebApp.ViewModels
{
    public class ContactManagementViewModel
    {
        public IEnumerable<Contact> Contacts { get; set; }
    }
}
