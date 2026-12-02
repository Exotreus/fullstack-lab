using Orders;

List<Order.OrderLine> fruitOrderLines = [
    new Order.OrderLine("Apple", 0.6m, 10),
    new Order.OrderLine("Banana", 0.8m, 5),
    new Order.OrderLine("Orange", 0.65m, 8),
    new Order.OrderLine("Dragonfruit", 2.5m, 4)
];

List<Order.OrderLine> suppliesOrderLines = [
    new Order.OrderLine("Notebook", 5.0m, 2),
    new Order.OrderLine("Pens", 1.5m, 10),
    new Order.OrderLine("Stapler", 12.0m, 1)
];

List<Order.OrderLine> badOrderLines = [
    new Order.OrderLine("InvalidProduct", -5.0m, 3),
    new Order.OrderLine("AnotherInvalidProduct", 17.0m, -3)
];

Order fruitOrder = new(fruitOrderLines);
Order suppliesOrder = new(suppliesOrderLines, 0.9);
Order badOrder = new(badOrderLines, -2.3);

Console.WriteLine(fruitOrder.PrintOrder());
Console.WriteLine(suppliesOrder.PrintOrder());
Console.WriteLine(badOrder.PrintOrder());