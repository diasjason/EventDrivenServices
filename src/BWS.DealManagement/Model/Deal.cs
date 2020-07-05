using System;

namespace BWS.DealManagement.Model
{
    public class Deal
    {
        public string DealId { get; set; }
        public string Name { get; set; }
        public DateTime CloseDate { get; set; }
        public string PropertyId { get; set; }
        public string ContactId { get; set; }
        public string Amount { get; set; }
        public string Status { get; set; }
    }
}
