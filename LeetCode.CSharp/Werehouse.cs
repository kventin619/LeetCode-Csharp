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

    public int Capacity { get; internal set; }


    public bool isFits(int amount) => products.Sum(x => x.Counter) < Capacity - amount;

    public void AddProduct(string productName, int amount)
    {
        var exProduct = _products.FirstOrDefault(x => x.Name == productName);

        if (!isFits(amount)) throw new WerehouseException("Out of capacity range");


        if (exProduct != null && amount > 0)
        {
            exProduct.Counter += amount;

        }
        else
        {
            _products.Add(new Product() { Name = productName, Counter = amount });
        }

    }



    public void RemoveProduct(string productName, int amount)
    {
        var exProduct = _products.FirstOrDefault(x => x.Name == productName);

        if (exProduct != null && amount > 0 && amount <= exProduct.Counter)
        {
            if (exProduct.Counter == amount)
            {
                _products.Remove(exProduct);
            }
            else
            {
                exProduct.Counter -= amount;
            }
        }
    }

    public class Product
    {
        public string Name { get; set; }
        public int Counter { get; set; }
    }
}
