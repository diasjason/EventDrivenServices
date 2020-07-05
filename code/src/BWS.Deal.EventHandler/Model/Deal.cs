using System;

namespace BWS.Deal.EventHandler.Model
{
    public class Deal
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime CloseDate { get; set; }
        public Property Property { get; set; }
        public Contact Contact { get; set; }
        public string Amount { get; set; }
        public string Status { get; set; }
    }
}
