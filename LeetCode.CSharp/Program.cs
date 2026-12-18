using System.Net.Http.Headers;
using System.Text.Json;
using CSharpPractice;
using LeetCode.CSharp;

public class Program
{
    public static List<Werehouse> _werehouses = new List<Werehouse>();
    public static string werehousesJson = "Werehouses.json";

    public static void Main(string[] args)
    {
        LoadWerehouse();
        var flag = false;

        while (!flag)
        {
            System.Console.WriteLine(
                "Please choose option : \n"
                    + " 1. Add werehouse \n"
                    + " 2. Add product \n"
                    + " 3. Remove warehouse\n"
                    + " 4. Remove product\n"
                    + " 5. Move product"
                    + "\n 0. Quit"
            );

            var enter = Console.ReadLine();

            switch (enter)
            {
                case "1":
                    AddWerehouse();
                    break;

                case "2":
                    AddProductToWerehouse();
                    break;

                case "3":
                    RemoveWarehouse();
                    break;

                case "4":
                    RemoveProduct();
                    break;

                case "5":
                    MoveProduct();
                    break;

                default:
                    System.Console.WriteLine("idi nahuj");
                    break;
            }
        }
    }

    /*

    */

    private static void MoveProduct()
    {
        System.Console.WriteLine("Choose from");
        var fromWerehouse = ChooseWarehouses();

        System.Console.WriteLine("Choose to");
        var toWerehouse = ChooseWarehouses(fromWerehouse);

        if (fromWerehouse != null && toWerehouse != null)
        {
            var moveProduct = ChooseProduct(fromWerehouse);

            _werehouses.First(x => x.Name == toWerehouse.Name).AddProduct(moveProduct);
            _werehouses.First(x => x.Name == fromWerehouse.Name).RemoveProduct(moveProduct);
            SaveWerehouseToFile();
        }
        else
        {
            System.Console.WriteLine("Wrong data");
        }
    }

    public static void LoadWerehouse()
    {
        if (File.Exists(werehousesJson))
        {
            _werehouses = JsonSerializer.Deserialize<List<Werehouse>>(
                File.ReadAllText(werehousesJson)
            );
        }
    }

    public static void SaveWerehouseToFile()
    {
        if (!File.Exists(werehousesJson))
        {
            File.Create(werehousesJson);
            // File.SetUnixFileMode(werehousesJson,UnixFileMode.UserExecute|UnixFileMode.UserWrite|UnixFileMode.UserRead);
        }
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };
        File.WriteAllText("Werehouses.json", JsonSerializer.Serialize(_werehouses, options));
    }

    public static void RemoveWarehouse()
    {
        var werehouse = ChooseWarehouses();
        if (werehouse != null)
        {
            _werehouses.Remove(werehouse);
            SaveWerehouseToFile();
        }
        else
        {
            System.Console.WriteLine("Incorrect number");
        }
    }

    public static void AddProductToWerehouse()
    {
        var werehouse = ChooseWarehouses();

        if (werehouse != null)
        {
            System.Console.WriteLine("Enter product");
            var enterProduct = Console.ReadLine();

            if (enterProduct.Length > 1)
            {
                werehouse.AddProduct(new Werehouse.Product() { Name = enterProduct });

                SaveWerehouseToFile();
            }
            else
            {
                System.Console.WriteLine("Must be more than 3 digits");
            }
        }
        else
        {
            System.Console.WriteLine("Incorrect number");
        }
    }

    public static Werehouse.Product ChooseProduct(Werehouse werehouse)
    {
        System.Console.WriteLine("Choose product ");
        var products = werehouse.products.OrderBy(x => x.Name).ToList();

        int i = 0;

        products.ForEach(x => System.Console.WriteLine($"{i++}. {x.Name} (x{x.Counter})"));

        var enter = int.TryParse(Console.ReadLine(), out int enterInt);

        if (enter)
        {
            var exProduct = products.FirstOrDefault(x => x.Name == products[enterInt].Name);

            if (exProduct != null)
            {
                return exProduct;
            }
            else
            {
                System.Console.WriteLine("No such product");
            }
        }
        else
        {
            System.Console.WriteLine("Incorrect number");
        }
        return null;
    }

    public static void RemoveProduct()
    {
        var werehouse = ChooseWarehouses();

        if (werehouse != null)
        {
            var exProduct = ChooseProduct(werehouse);

            if (exProduct != null)
            {
                werehouse.products.Remove(exProduct);
                SaveWerehouseToFile();
            }
        }
    }

    private static Werehouse? ChooseWarehouses(Werehouse excludeWerehouse = null)
    {
        var printWerehouses = _werehouses.OrderBy(x => x.Name).ToList();

        if (excludeWerehouse != null)
        {
            printWerehouses.Remove(excludeWerehouse);
        }

        System.Console.WriteLine("Choose werehouse");

        // _werehouses.ForEach( x => System.Console.WriteLine(x.Name));

        for (int i = 0; i < printWerehouses.Count; i++)
        {
            System.Console.WriteLine(i + ". " + printWerehouses[i].Name);
        }

        var enter = int.TryParse(Console.ReadLine(), out int enterInt);

        if (enter)
        {
            var werehouse = _werehouses.FirstOrDefault(x =>
                x.Name == printWerehouses[enterInt].Name
            );
            return werehouse;
        }

        return null;
    }

    public static void AddWerehouse()
    {
        System.Console.WriteLine("Choose name");
        var name = Console.ReadLine();

        if (_werehouses.Any(x => x.Name == name))
        {
            System.Console.WriteLine("Name allready exists");
            System.Console.ReadLine();
            return;
        }

        _werehouses.Add(new Werehouse() { Name = name });
        SaveWerehouseToFile();
    }
}
