using OrderManagementSystemFrontend.Client.Models;

namespace OrderManagementSystemFrontend.Client.RepositoryContracts
{
    public interface IOrderRepositoryAsync
    {
        Task<IEnumerable<OrderViewModel>> GetAllOrders();
        Task<OrderViewModel> CreateOrderAsync(OrderInputModel orderInputModel);
        Task<OrderViewModel> UpdateOrderAsync(OrderUpdateModel orderUpdateModel);
        Task<OrderViewModel> DeleteOrderAsync(int id);
    }
}
