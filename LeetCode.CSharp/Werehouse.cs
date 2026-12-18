using System;
using System.Diagnostics.Tracing;
using System.Net.Http.Headers;
using System.Linq;

namespace LeetCode.CSharp;

public class Werehouse
{

public int Id {get; set;}
public string Name {get; set;}

private List<Product> _products {get; set;} = new List<Product>();
public List<Product> products {get { return _products;}}

public void AddProduct (Product product)
    {
        var exProduct = _products.FirstOrDefault(x => x.Name == product.Name);
        if(exProduct == null) {
            exProduct = product;
            _products.Add(exProduct);
        
    } 
            exProduct.Counter++;
        
    }

    public void RemoveProduct (Product product)
    {
        var exProduct = _products.FirstOrDefault(x => x.Name == product.Name);
        if(exProduct != null) {
            if(exProduct.Counter > 1)
            {
                exProduct.Counter--;
            }
     else
        {
            _products.Remove(exProduct);
        }
    
}
    }





public class Product
{
    

    public int Id {get; set;}
    public string Name {get; set;}
    public int Counter {get; set;} = 0;

}
}
