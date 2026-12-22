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

        var eMessage = string.Empty;

        while (!flag)
        {
            Console.Clear();
            if (eMessage != string.Empty)
            {
                Console.WriteLine(eMessage);
                eMessage = string.Empty;
            }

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

            try
            {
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
            catch (WerehouseException e)
            {

                eMessage = e.Message;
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

            Console.WriteLine("Amount: ");
            if (int.TryParse(Console.ReadLine(), out int amount))
            {

                fromWerehouse.RemoveProduct(moveProduct.Name, amount);
                toWerehouse.AddProduct(moveProduct.Name, amount);
                SaveWerehouseToFile();

            }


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
            try
            {
                _werehouses = JsonSerializer.Deserialize<List<Werehouse>>(
                    File.ReadAllText(werehousesJson)
                );
            }
            catch (Exception ex)
            {

            }



        }
    }

    public static void SaveWerehouseToFile()
    {
        if (!File.Exists(werehousesJson))
        {
            using (var fileCreate = File.Create(werehousesJson))
            {

            }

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
            var enterProductName = Console.ReadLine();

            if (enterProductName.Length > 1)
            {
                Console.WriteLine("Amount: ");
                if (int.TryParse(Console.ReadLine(), out int amount))
                {
                    werehouse.AddProduct(enterProductName, amount);

                    SaveWerehouseToFile();
                }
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

        if (!enter || enterInt >= i || enterInt <= 0) throw new WerehouseException("Incorrect product");

        var exProduct = products.FirstOrDefault(x => x.Name == products[enterInt].Name);

        if (exProduct == null) System.Console.WriteLine("No such product");


        return exProduct;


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

            var productSum2 = printWerehouses[i].products.Sum(x => x.Counter);
            System.Console.WriteLine($"{i}. {printWerehouses[i].Name}. Products sumarry = {productSum2}");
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

        _werehouses.Add(new Werehouse() { Name = name, Capacity = 20 });
        SaveWerehouseToFile();
    }
}
