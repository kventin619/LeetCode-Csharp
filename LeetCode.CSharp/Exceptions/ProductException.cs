using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.CSharp.Exceptions
{
    internal class ProductException : Exception
    {

        public ProductException() { }

        public ProductException(string message) : base(message)
        {
        }
    }
}
