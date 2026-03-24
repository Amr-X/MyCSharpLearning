using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays
{
    class Program
    {
        class Address {
            string address;
            public Address(string address)
            {
                this.address = address;
            }
            public Address(Address a)
            {
                this.address = a.address;   
            }
        }
        class Employee:ICloneable // Cloneable is old
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public Address Address { get; set; }
            public Employee(int id, string name)
            {
                Id = id;
                Name = name;
            }
            public Employee(Employee e)
            {
                Id = e.Id;
                Name = e.Name; // This is immutable so it's okay? I don't get that
                // For ref members
                Address = new Address(e.Address);
            }
            public Object Clone()
            {
                return new Employee(Id, Name);
            }
        }
        struct EmployeeStruct { 
            public int Id { get; set; } 
            public string Name { get; set; }
        }
        static void Arrays()
        {
            // Array Initializer
            int[] arr = new int[] { 10, 10, 10 };
            // Arrays are of type System.Array
            Array arr2 = new int[] { 10, 10 };

            // Arrays holding ref types
            // arr -> [refEmp1,refEmp2,refEmp3] -> Bad for Cache Locality
            Employee[] arrRef = new Employee[]
            {
                new Employee(id:10,name:"a"),
                new Employee(id:20,name:"c"),
                new Employee(id:40,name:"r"),
            };

            // C# 9.0 - New way
            Employee[] arrRef1 =
            {
                new(id:10,name:"a"),
                new(id:20,name:"a"),
                new(id:30,name:"b")
            };


            // Array holding value types
            // arr -> [object,object,object]
            EmployeeStruct[] arrStruct = new EmployeeStruct[]
            {
                new EmployeeStruct(){Id = 10,Name = "a"}
            };

            // 2D Array
            int[,] twoDArray = new int[,]
            {
                {0,1,2},
                {1,3,4},
                {2,4,5},
            };
            twoDArray.

        }
        static public void ShallowCopy()
        {
            Employee[] arr = new Employee[3] {
            new Employee(id:10,name:"a"),
            new Employee(id:20,name:"a"),
            new Employee(id:30,name:"b")
           };

            Employee[] newArr = new Employee[4];
            arr.CopyTo(newArr, 1);

            Employee[] clonedArray= (Employee[])arr.Clone();
            // We are copying all the references in arr to newArr -> Not the object
            // Both arrays point to same object

            foreach(var emp in newArr)
            {
                Console.WriteLine(emp?.Id);
            }
        }
        static public void DeepCopy()
        {
            Employee[] arr = new Employee[3] {
            new Employee(id:10,name:"a"),
            new Employee(id:20,name:"a"),
            new Employee(id:30,name:"b")
           };

            Employee[] newArr = new Employee[3];

            // Both
            for (int i = 0; i < newArr.Length; i++) newArr[i] = (Employee)arr[i].Clone();
            for (int i = 0; i < newArr.Length; i++) newArr[i] = new Employee(arr[i]);

        }
        static public void Main()
        {

            Arrays();
            ShallowCopy();
            DeepCopy();

        }
    }
}
