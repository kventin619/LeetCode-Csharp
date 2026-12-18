using System;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Net.Http.Headers;

namespace LeetCode.CSharp;

public class Werehouse
{
    public string Name { get; set; }

    private List<Product> _products { get; set; } = new List<Product>();
    public List<Product> products
    {
        get { return _products; }
        set { _products = value; }
    }

    public void AddProduct(Product product)
    {
        var exProduct = _products.FirstOrDefault(x => x.Name == product.Name);
        if (exProduct == null)
        {
            exProduct = product;
            _products.Add(exProduct);
        }
        exProduct.Counter++;
    }

    public void RemoveProduct(Product product)
    {
        var exProduct = _products.FirstOrDefault(x => x.Name == product.Name);
        if (exProduct != null)
        {
            if (exProduct.Counter > 1)
            {
                product.Counter--;
            }
            else
            {
                _products.Remove(exProduct);
            }
        }
    }

    public class Product
    {
        public string Name { get; set; }
        public int Counter { get; set; } = 0;
    }
}
