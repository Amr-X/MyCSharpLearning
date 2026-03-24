using System;
using System.Collections.Generic;

namespace Collection
{

    internal class Employee:IEquatable<Employee>,IComparable<Employee>
    {

        public int Id { get;  set; } 
        public string Name { get; set; }    
        public string Email { get;  set; }
        public Employee(int id ,string name,string email) {
            Id = id;
            Name = name;
            Email = email;
        }
        public Employee() { }

        public override string ToString() => $"Id: {Id}, Name: {Name}, EmailAdreess: {Email}.";

        // How Employee == Employee?
        // If not defined it uses them as objects (Where they live in memory) Object.Equal(object)
        public bool Equals(Employee other) => Id == other.Id && Name == other.Name &&  Email == other.Email;

        // So, Why not override System.Object.Equal(object)
        // More type safe - Performance - Avoid Boxing and unboxing for struct types


        // To use sort method
        public int CompareTo(Employee other)
        {
            // is 5 CompareTo 4? Yes -> +1
            // is 5 CompareTo 6? No -> -1
            // is 5 CompareTo 5? Neutral 0
            if (Id >  other.Id) return 1;
            if(Id < other.Id) return -1;
            return 0;

            // Or Use defaulted CompareTo in primitive type

            // By Id
            return Id.CompareTo(other.Id);

            // By Name
            return Name.CompareTo(other.Name);
        }


    }

    // CustomComperator
    internal class CustomEmployeeComparer : IComparer<Employee>
    {
        public SortByType SortBY { get; set; }

        public CustomEmployeeComparer(SortByType type = SortByType.Id)
        {
            SortBY = type;
        }
        public int Compare(Employee x, Employee y)
        {
            if (SortBY == SortByType.Id)
            {
                return x.Id.CompareTo(y.Id);
            }
            else if (SortBY == SortByType.Name)
            {
                return x.Name.CompareTo(y.Name);
            }
            else if(SortBY == SortByType.Email)
            {
                return y.Email.CompareTo(x.Email);
            }
            return 0; // Shouldn't come here

        }

        public enum SortByType
        {
            Id,
            Name,
            Email
        }

    }
}
