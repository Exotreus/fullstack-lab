using System.Text;

namespace Orders {
    public class Order(List<Order.OrderLine> orderLines, double discount = 0) {
        public class OrderLine(string productName, decimal unitPrice, int quantity) {
            public string ProductName { get; private set; } = productName;
            public decimal UnitPrice { get; private set; } = Math.Max(unitPrice, 0.0m);
            public int Quantity { get; private set; } = Math.Max(quantity, 0);

            public override string ToString() {
                return $"{ProductName} - {UnitPrice:C} (x{Quantity})";
            }
        }

        private readonly List<OrderLine> lines = [.. orderLines];

        public IReadOnlyList<OrderLine> OrderLines => lines;
        public double Discount { get; private set; } = Math.Clamp(discount, 0, 1);

        public decimal Total() {
            return lines.Sum(line => line.UnitPrice * line.Quantity) * (decimal)(1 - Discount);
        }

        public string PrintOrder() {
            StringBuilder orderDetails = new("Order Details:\n");

            foreach (OrderLine line in lines) {
                orderDetails.AppendLine(line.ToString());
            }

            orderDetails.AppendLine($"Discount: {Discount:P}");
            orderDetails.AppendLine($"Total: {Total():C}");
            return orderDetails.ToString();
        }
    }
}
