using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnonymousTypes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Let's say we have a big object like Product with alot of fields
            // We got it from somewhere but we only need to deal with a portion of it
            // Like only id,name,price -> Ignore anything else

            // We should create a class to hold that like a Class MiniProduct
            // But what if we have a way to tell the compiler to do that since I only need it this time and I don't really want to use it that much

            // Anonymous Type
            // 1. No Setter for this generated class 'a' - ReadOnly
            // 2. Can only be cast to Object Type
            // 3. Can't assign null to the property - Why? Because compiler can't infer the type of the property
            var myMiniProduct = new {ProductId = 100,ProductName = "Product name",ProductPrice = 10000};
            //var user2 = new {PersonId = 1000,PersonName = null,PersonProduct = null};

            // Nested // Class b{ a PersonProduct {get;}}
            var user = new {PersonId = 1000,PersonName = "UserName",PersonProduct = myMiniProduct};


            // Array
            // Must be of same type
            var arrayMiniProducts = new[]
            {
                new {ProductId = 1000,ProductName = "Product name 2",ProductPrice =100},
                new {ProductId = 1000,ProductName = "Product name 3",ProductPrice = 1000}
                ,myMiniProduct  // Compiler smart enough to reuse that class 
                ,null
            };

            // Compiler also overrides the object methods (Equal - GetHashCode - ToString)
        }
    }
}
