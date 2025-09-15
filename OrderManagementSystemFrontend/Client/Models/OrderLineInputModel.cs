using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystemFrontend.Client.Models
{
    public class OrderLineInputModel
    {
        public int OrderId { get; set; }

        public string ProductName { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal LineTotal => UnitPrice * Quantity;
    }
}
