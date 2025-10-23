using DatabaseSeeder;

class Program
{
    static void Main(string[] args)
    {
        Seeder.Seed("C:\\Users\\nayza\\Desktop\\database.xlsx");
        Console.WriteLine("Export Data Successfully");
    }
}