using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystemFrontend.Client.Models
{
    public class OrderLineUpdateModel
    {
        public int OrderLineId { get; set; }

        public int OrderId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }
    }
}
