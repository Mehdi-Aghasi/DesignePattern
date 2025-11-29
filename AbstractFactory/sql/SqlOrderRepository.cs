namespace AbstractFactory.sql;

public class SqlOrderRepository:IOrderRepository
{
    public void CreateOrder(int id)
    {
        Console.WriteLine($"SQL: Create order {id}");
    }
}