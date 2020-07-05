using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApp.Models;

namespace WebApp.ViewModels
{
    public class DealManagementNewViewModel
    {
        public Deal Deal { get; set; }
        public IEnumerable<SelectListItem> Contacts { get; set; }
        public IEnumerable<SelectListItem> Properties { get; set; }
        public string SelectedContactId { get; set; }
        public string SelectedPropertyId { get; set; }
    }
}
