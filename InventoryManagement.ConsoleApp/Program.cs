using System;

using System.Net.Http;

using System.Text;

using System.Text.Json;

using System.Threading.Tasks;

class Program

{

    private static readonly HttpClient client = new HttpClient

    {

        BaseAddress = new Uri("https://localhost:7140/api/")

    };

    static async Task Main()

    {

        while (true)

        {

            ShowMenu();

            Console.Write("Enter choice: ");

            string choice = Console.ReadLine();

            try

            {

                switch (choice)

                {

                    case "1":

                        await AddProduct();

                        break;

                    case "2":

                        await ViewAllProducts();

                        break;

                    case "3":

                        await ViewProductById();

                        break;

                    case "4":

                        await UpdateProduct();

                        break;

                    case "5":

                        await DeleteProduct();

                        break;

                    case "6":

                        await SearchProducts();

                        break;

                    case "7":

                        Console.WriteLine("Exiting...");

                        return;

                    default:

                        Console.WriteLine("Invalid choice");

                        break;

                }

            }

            catch (Exception ex)

            {

                Console.WriteLine($"Error: {ex.Message}");

            }

        }

    }


    static void ShowMenu()

    {

        Console.WriteLine("\n--- Inventory Management ---");

        Console.WriteLine("1. Add Product");

        Console.WriteLine("2. View All Products");

        Console.WriteLine("3. View Product by ID");

        Console.WriteLine("4. Update Product");

        Console.WriteLine("5. Delete Product");

        Console.WriteLine("6. Search Products");

        Console.WriteLine("7. Exit");

    }


    static async Task AddProduct()

    {

        Console.Write("Name: ");

        string name = Console.ReadLine();

        Console.Write("Category: ");

        string category = Console.ReadLine();

        Console.Write("Price: ");

        decimal price = decimal.Parse(Console.ReadLine());

        Console.Write("Quantity: ");

        int quantity = int.Parse(Console.ReadLine());

        var product = new

        {

            name,

            category,

            price,

            quantity

        };

        await SendRequest("products", HttpMethod.Post, product);

    }

    static async Task ViewAllProducts()

    {

        var response = await client.GetAsync("products");

        Console.WriteLine(await response.Content.ReadAsStringAsync());

    }

    static async Task ViewProductById()

    {

        Console.Write("Enter Product ID: ");

        int id = int.Parse(Console.ReadLine());

        var response = await client.GetAsync($"products/{id}");

        Console.WriteLine(await response.Content.ReadAsStringAsync());

    }

    static async Task UpdateProduct()

    {

        Console.Write("Product ID: ");

        int id = int.Parse(Console.ReadLine());

        Console.Write("Name: ");

        string name = Console.ReadLine();

        Console.Write("Category: ");

        string category = Console.ReadLine();

        Console.Write("Price: ");

        decimal price = decimal.Parse(Console.ReadLine());

        Console.Write("Quantity: ");

        int quantity = int.Parse(Console.ReadLine());

        var product = new

        {

            name,

            category,

            price,

            quantity

        };

        await SendRequest($"products/{id}", HttpMethod.Put, product);

    }

    static async Task DeleteProduct()

    {

        Console.Write("Product ID: ");

        int id = int.Parse(Console.ReadLine());

        var response = await client.DeleteAsync($"products/{id}");

        Console.WriteLine(await response.Content.ReadAsStringAsync());

    }

    static async Task SearchProducts()

    {

        Console.Write("Name : ");

        string name = Console.ReadLine();

        Console.Write("Category : ");

        string category = Console.ReadLine();

        var response = await client.GetAsync($"products/search?name={name}&category={category}");

        Console.WriteLine(await response.Content.ReadAsStringAsync());

    }


    static async Task SendRequest(string url, HttpMethod method, object body)

    {

        var json = JsonSerializer.Serialize(body);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response =

            method == HttpMethod.Post

                ? await client.PostAsync(url, content)

                : await client.PutAsync(url, content);

        Console.WriteLine(await response.Content.ReadAsStringAsync());

    }

}

