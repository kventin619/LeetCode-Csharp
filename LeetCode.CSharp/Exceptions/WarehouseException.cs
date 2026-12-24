using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.CSharp.Exceptions
{
    internal class WarehouseException : Exception
    {
        
        public WarehouseException() { }

        public WarehouseException(string message) : base(message) { }

    }

}
