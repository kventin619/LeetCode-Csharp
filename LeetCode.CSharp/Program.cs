using System.Text.Json;
using CSharpPractice;
using LeetCode.CSharp;

public class Program

{

    public static List<Werehouse> _werehouses = new List<Werehouse>();
    public static string werehousesJson = "Werehouses.json";

public static void Main (string [] args)
    {

        LoadWerehouse();
    var flag = false;
    

    while(!flag)
        {
            
            System.Console.WriteLine(@"Please choose option : 
            1. Add werehouse 
            2. Add product
            3. Remove product
            
            0. Quit"
            );

            var enter = Console.ReadLine();

            switch(enter)
            {
                case "1":
                AddWerehouse();
                break;
                
                case "2":
                AddProductToWerehouse();
                break;
                

                default:
                System.Console.WriteLine("idi nahuj");
                break;
            


            }


        }
    
    }

    public static void LoadWerehouse()
    {
        if(File.Exists(werehousesJson))
        {
            _werehouses = JsonSerializer.Deserialize<List<Werehouse>>(File.ReadAllText(werehousesJson));

        }
    }

    public static void SaveWerehouseToFile()
    {
        if(!File.Exists(werehousesJson)) {
            File.Create(werehousesJson);
            // File.SetUnixFileMode(werehousesJson,UnixFileMode.UserExecute|UnixFileMode.UserWrite|UnixFileMode.UserRead);
        }

        File.WriteAllText("Werehouses.json", JsonSerializer.Serialize(_werehouses));


    }

    public static void AddProductToWerehouse()
    {
        System.Console.WriteLine("Choose werehouse");
        
        // _werehouses.ForEach( x => System.Console.WriteLine(x.Name));
        for(int i = 0; i < _werehouses.Count ; i++)
        {
            System.Console.WriteLine(i + ". " + _werehouses[i].Name);
        }
    

        var enter = int.TryParse(Console.ReadLine(), out int enterInt);
        
        if(enter)
        {
            var  werehouse = _werehouses.FirstOrDefault(x => x.Name == _werehouses[enterInt].Name);
        
            System.Console.WriteLine("Enter product");
            var enterProduct = Console.ReadLine();

            werehouse.AddProduct(new Werehouse.Product()
            {
                Name = enterProduct
            });

            SaveWerehouseToFile();
        } else
        {
            System.Console.WriteLine("Incorrect number");
        }


    }

    public static void AddWerehouse()
    {
        System.Console.WriteLine("Choose name");
        var name = Console.ReadLine();

        if(_werehouses.Any(x => x.Name == name)) {
        System.Console.WriteLine("Name allready exists");
        System.Console.ReadLine();
         return;
        }

        _werehouses.Add(new Werehouse()
        {
            Name = name
        });
            SaveWerehouseToFile();

    
    }
    
    
    
        
    }



