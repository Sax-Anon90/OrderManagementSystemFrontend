using OrderManagementSystemFrontend.Client.Models;
using OrderManagementSystemFrontend.Client.RepositoryContracts;

namespace OrderManagementSystemFrontend.Client.RepositoryImplementations
{
    public class OrderLineRepositoryAsync : IOrderLineRepositoryAsync
    {
        public OrderLineRepositoryAsync()
        {
            
        }
        public Task<OrderLineViewModel> CreateOrderLineAsync(OrderLineUpdateModel orderLine)
        {
            throw new NotImplementedException();
        }

        public Task<OrderLineViewModel> GetOrderLineByOrderIdAsync(int orderId)
        {
            throw new NotImplementedException();
        }

        public Task<OrderLineViewModel> UpdateOrderLine(OrderLineInputModel orderLine)
        {
            throw new NotImplementedException();
        }
    }
}
