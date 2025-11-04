using System;

class Program
{
    static void Main()
    {
        Console.Write("Nhập mã mặt hàng: ");
        string code = Console.ReadLine();

        Console.Write("Nhập tên mặt hàng: ");
        string name = Console.ReadLine();

        Console.Write("Nhập giá: ");
        double price = double.Parse(Console.ReadLine());

        Console.Write("Nhập loại (Sách hoặc Vở): ");
        string category = Console.ReadLine();

        try
        {
            Article a = new Article(code, name, price, category);
            Console.WriteLine("\nThông tin mặt hàng:");
            Console.WriteLine(a.ToString());
        }
        catch (InvalidCategoryException ex)
        {
            Console.WriteLine("Lỗi: " + ex.Message);
        }
    }
}