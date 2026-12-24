using System.Net.Http.Headers;
using System.Text.Json;
using CSharpPractice;
using LeetCode.CSharp;
using LeetCode.CSharp.Exceptions;

public class Program
{
    public static List<Warehouse> _werehouses = new List<Warehouse>();
    public static string werehousesJson = "Werehouses.json";
    public static ConsoleMenu consoleMenu = new ConsoleMenu();


    public static void Main(string[] args)
    {
        Console.CursorVisible = false;

        //TestClass.Run(); Console.ReadLine();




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




            var menuList = new List<string> {
                " Add warehouse",
                " Add product",
                " Remove warehouse",
                " Remove product",
                " Move product",
                " Split drop",
                " Quit" };

           

            var enter = consoleMenu.ShowMenu("Warehouse Manager", menuList);

            try
            {
                switch (enter)
                {
                    case 0:
                        AddWerehouse();
                        break;

                    case 1:
                        AddProductToWerehouse();
                        break;

                    case 2:
                        RemoveWarehouse();
                        break;

                    case 3:
                        RemoveProduct();
                        break;

                    case 4:
                        MoveProduct();
                        break;

                    case 5:
                        SplitDropMenu();
                        break;

                    default:
                        System.Console.WriteLine("No such option. Please choose from the list");
                        break;
                }
            }
            catch (Exception e)
            {

                eMessage = e.Message;
            }
        }
    }

    /*

    */

    // nuzhen debug, sohranaet -1 capacity

    // split beret kolichestvo snachala skolko mozhno polozhitj v main warehouse
    // potom nuzhen spisok bez main , otsortirovanij po capacityLeft
    // bratj capacityleft, i pihatj skolko lezet tovara
    // delatj do teh por poka ne zakonchitsja amountLeft

    public static void SplitDropMenu()
    {
        Console.WriteLine("Choose main warehouse");

        var choosedWarehouse = ChooseWarehouses();

        System.Console.WriteLine("Enter product");
        var enterProductName = Console.ReadLine();

        if (enterProductName.Length > 1)
        {
            Console.WriteLine("Amount: ");
            if (int.TryParse(Console.ReadLine(), out int amount) && amount > 0)
            {
                SplitDrop(enterProductName, amount, choosedWarehouse);
            }
            else
            {
                Console.WriteLine("Please enter positive number");
                Console.ReadLine();
            }
        }
        else
        {
            System.Console.WriteLine("Must be more than 3 digits");
        }
    }

    public static void SplitDrop(string productName, int amount, Warehouse? mainWarehouse = null)
    {
        var allWHCapacitySum = _werehouses.Sum(x => x.CapacityLeft());


        if (allWHCapacitySum < amount)
        {
            Console.WriteLine("There is not enough space in all warehouses");
            Console.ReadLine();
            return;
        }



        var amountLeft = amount;

        var werehousesForSplit = _werehouses;

        if (mainWarehouse != null)
        {
            var mainWHcapacityLeft = mainWarehouse.CapacityLeft();

            mainWarehouse.AddProduct(productName, mainWHcapacityLeft);
            amountLeft -= mainWHcapacityLeft;
            werehousesForSplit = werehousesForSplit.Where(x => x != mainWarehouse).ToList();
        }



        werehousesForSplit = werehousesForSplit.OrderByDescending(x => x.CapacityLeft()).ToList();

        foreach (var sortedWarehouse in werehousesForSplit)
        {
            var capacityLeft = sortedWarehouse.CapacityLeft();

            if (capacityLeft >= amountLeft)
            {
                sortedWarehouse.AddProduct(productName, amountLeft);
                break;
            }
            else
            {
                sortedWarehouse.AddProduct(productName, capacityLeft);
                amountLeft -= capacityLeft;
            }

        }
        SaveWerehouseToFile();

    }

    public static void MoveProduct()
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
                _werehouses = JsonSerializer.Deserialize<List<Warehouse>>(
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
            System.Console.WriteLine("No such warehouse. Please choose from the list"); // i etu proverku mozhno polozhitj v chooseWarehouse s exception
        }
    }

    public static void AddProductToWerehouse()
    {
        var werehouse = ChooseWarehouses();

        if (werehouse != null)
        {
            var productName = consoleMenu.AskString("Name Product");
            var productAmount = consoleMenu.AskInt("Enter Amount");

            werehouse.AddProduct(productName, productAmount);
            SaveWerehouseToFile();
        }
        
    }

    public static Warehouse.Product ChooseProduct(Warehouse werehouse)
    {
        System.Console.WriteLine("Choose product ");
        var products = werehouse.products.OrderBy(x => x.Name).ToList();

        int i = 0;
        products.ForEach(x => System.Console.WriteLine($"{i++}. {x.Name} (x{x.Counter})"));

        var enter = int.TryParse(Console.ReadLine(), out int enterInt);

        if (!enter || enterInt >= i || enterInt <= 0) throw new ProductException("No such product. Please choose from the list ");


        //var exProduct = products.FirstOrDefault(x => x.Name == products[enterInt].Name);

        //if (exProduct == null) System.Console.WriteLine("No such product");


        //return exProduct;

        return products[enterInt];


    }

    public static void RemoveProduct()
    {
        var werehouse = ChooseWarehouses();

        if (werehouse != null)
        {
            var exProduct = ChooseProduct(werehouse);

            //if (exProduct != null)
            //{
            //    werehouse.products.Remove(exProduct);
            //    SaveWerehouseToFile();
            //}
        }
        else Console.WriteLine("No such warehouse. Please choose frome the list");
    }

    private static Warehouse? ChooseWarehouses(Warehouse excludeWerehouse = null)
    {


        var printWerehouses = _werehouses.OrderBy(x => x.Name).ToList();

        if (excludeWerehouse != null)
        {
            printWerehouses.Remove(excludeWerehouse);
        }

        string title = "Choose warehouse";
        var warehouseStringList = printWerehouses
            .Select(x => new string($"{x.Name} [{x.CapacityUsed()}/{x.Capacity}]"));

        consoleMenu.DrawMenu(title, warehouseStringList.ToList());


        var enterInt = consoleMenu.ShowMenu(title, warehouseStringList.ToList());

        if (enterInt == -1)
        {
            return null;
        }

        var werehouse = _werehouses.FirstOrDefault(x =>
                x.Name == printWerehouses[enterInt].Name
            );
        return werehouse;

        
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

        Console.WriteLine("Choose capacity");
        var enter = int.TryParse(Console.ReadLine(), out int intCapacity);
        if (enter && intCapacity >= 0) // debug tut 
        {
            _werehouses.Add(new Warehouse(name, intCapacity));
            SaveWerehouseToFile();
        }
        else
        {
            Console.WriteLine("Please set only positive number");
            Console.ReadLine();
        }
    }
}


