using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main
{
    public class Employee
    {
        private int _id;
        private string _name;
        private int _age;

        // Properties
        public int Id
        {
            set
            {
                if(value > 100) _id = value;
            }
            get
            {
                return _id;
            }
        }
        public string Name
        {
            set
            {
                if(value.Length > 2) _name = value; 
            }
            get
            {
                return _name;
            }
        }
        public int Age
        {
            set { if(value <= 100 && value >= 0) _age = value; }
            get { return _age; }
        }
        // Auto-Implemented Property -> Creates private _field
        public int Salary
        {
            set;
            get;
        }
        public int Tax
        {
            // set; // Write-Only property Can't be with Auto-Implemented Property
            get; // Read-Only property 
        }
        // Auto-Implemented Property -> Creates private _field = default value
        public string Origin { /*Stricter Access Modifier*/get; set; } = "Unknown";


        // Indexers -> Parameterized properties -> It's like Operator[]
        private int[] salaryHistory = new int[12];

        public int this[int i]
        {
            set => salaryHistory[i] = value;
            get => salaryHistory[i - 1];
        }



    }    
}
