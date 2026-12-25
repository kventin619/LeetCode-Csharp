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

                    case 6:
                        Environment.Exit(0);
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

        var choosedWarehouse = ChooseWarehouses(null,"Choose Main Warehouse (Optional)");

        var enterProductName = consoleMenu.AskString("Name product");

        var amount = consoleMenu.AskInt("Enter amount");

        SplitDrop(enterProductName, amount, choosedWarehouse);
 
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

            var amount = consoleMenu.AskInt("Enter amount");
            fromWerehouse.RemoveProduct(moveProduct.Name, amount);
            toWerehouse.AddProduct(moveProduct.Name, amount);
            SaveWerehouseToFile();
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

        }
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };
        File.WriteAllText("Werehouses.json", JsonSerializer.Serialize(_werehouses, options));
    }



    private static Warehouse? ChooseWarehouses(Warehouse excludeWerehouse = null, string title = "Choose warehouse")
    {


        var printWerehouses = _werehouses.OrderBy(x => x.Name).ToList();

        if (excludeWerehouse != null)
        {
            printWerehouses.Remove(excludeWerehouse);
        }

        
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



    public static Warehouse.Product ChooseProduct(Warehouse werehouse)
    {

        var products = werehouse.products.OrderBy(x => x.Name).ToList();

        var productStringList = products.Select(x => new string($"{x.Name} (x{x.Counter})"));

        var choosedInt = consoleMenu.ShowMenu("Choose Product", productStringList.ToList());

        if (choosedInt == -1)
        {
            return null;
        }

        return products[choosedInt];


    }

    public static void RemoveWarehouse()
    {
        var werehouse = ChooseWarehouses();
        if (werehouse != null)
        {
            _werehouses.Remove(werehouse);
            SaveWerehouseToFile();
        }

    }

    public static void RemoveProduct()
    {
        var werehouse = ChooseWarehouses();


        if (werehouse != null)
        {
            var exProduct = ChooseProduct(werehouse);

            if (exProduct != null)
            {
                var amountToRemove = consoleMenu.AskInt("Enter Amount");
                werehouse.RemoveProduct(exProduct.Name, amountToRemove);
                SaveWerehouseToFile();
            }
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

    public static void AddWerehouse()
    {
        var warehousetName = consoleMenu.AskString("Name Warehouse");

        if (_werehouses.Any(x => x.Name == warehousetName))
        {
            System.Console.WriteLine("Name allready exists");
            System.Console.ReadLine();
            return;
        }

        var enterCapacity = consoleMenu.AskInt("Enter Capacity");

        _werehouses.Add(new Warehouse(warehousetName, enterCapacity));
        SaveWerehouseToFile();
    }
}


