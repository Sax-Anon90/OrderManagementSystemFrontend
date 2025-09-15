using OrderManagementSystemFrontend.Client.Models;
using OrderManagementSystemFrontend.Client.RepositoryContracts;

namespace OrderManagementSystemFrontend.Client.RepositoryImplementations
{
    public class OrderRepositoryAsync : IOrderRepositoryAsync
    {
        public OrderRepositoryAsync()
        {
            
        }
        public Task<OrderViewModel> CreateOrderAsync(OrderInputModel orderInputModel)
        {
            throw new NotImplementedException();
        }

        public Task<OrderViewModel> DeleteOrderAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<OrderViewModel>> GetAllOrders()
        {
            throw new NotImplementedException();
        }

        public Task<OrderViewModel> UpdateOrderAsync(OrderUpdateModel orderUpdateModel)
        {
            throw new NotImplementedException();
        }
    }
}
