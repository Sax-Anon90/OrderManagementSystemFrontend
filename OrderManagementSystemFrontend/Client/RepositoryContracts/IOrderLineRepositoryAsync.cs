using OrderManagementSystemFrontend.Client.Models;

namespace OrderManagementSystemFrontend.Client.RepositoryContracts
{
    public interface IOrderLineRepositoryAsync
    {
        Task<OrderLineViewModel> GetOrderLineByOrderIdAsync(int orderId);
        Task<OrderLineViewModel> UpdateOrderLine(OrderLineInputModel orderLine);
        Task<OrderLineViewModel> CreateOrderLineAsync(OrderLineUpdateModel orderLine);



    }
}
