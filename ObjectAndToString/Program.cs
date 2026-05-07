enum OrderStatus
{
    Pending,  //Default value is 0
    Shipped,  //Default value is 1
    Delivered //Default value is 2
}

class Order
{
    public int Id;
    public string Name;
    public  OrderStatus Status;

    //Override the ToString() method to provide a custom string representation of the Order object
    public override string ToString()
    {
        return $"Order Id: {Id}, Name: {Name}, Status: {Status}";
    }
}

class Program
{
    static void Main()
    {
        //Object of order
        Order order = new Order
        {
            Id = 2,
            Name = "Laptop",
            Status = OrderStatus.Pending
        };

        Console.WriteLine(order);

        Console.WriteLine(order.GetType());  //output : Order
        Console.WriteLine(typeof(Order));
        Console.WriteLine(order.Id.GetType());

        object obj = order; // Implicitly converting Order to object

        Console.WriteLine(obj.GetType());

        //Enum
        Console.WriteLine("\n Enum Details");
        Console.WriteLine($"Order Status: {order.Status}");
        Console.WriteLine($"Order Status as integer: {(int)order.Status}");


        //Enum Parsing
        OrderStatus statusFromString = 
            (OrderStatus)Enum.Parse(typeof(OrderStatus), "Shipped");
        Console.WriteLine($"Parsed Order Status: {statusFromString}");
    }
}