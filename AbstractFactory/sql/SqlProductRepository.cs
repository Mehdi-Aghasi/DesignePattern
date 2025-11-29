namespace AbstractFactory.sql;

public class SqlProductRepository:IProductRepository
{
    public void AddProduct(string name)
    {
        Console.WriteLine($"SQL: Add product {name}");
    }
}