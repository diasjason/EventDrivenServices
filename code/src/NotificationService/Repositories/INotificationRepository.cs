using BWS.NotificationService.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BWS.NotificationService.Repositories
{
    public interface INotificationRepository
    {
        Task RegisterCustomerAsync(Customer customer);
        Task<Customer> GetCustomerAsync(string customerId);
    }
}
