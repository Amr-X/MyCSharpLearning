using System;

namespace ClassLibrary
{
    public class Employee
    {
        public int _empID;
        public string _empName;
        public int _salaryPerHour;
        public int _noOfWorkingHours;
        public int _netSalary;

        readonly string _departmentName;

        static int _id = 0;
        static string _OrgName = "Amr Inc.";
        const string _typeOfEmp = "Contract Based";

        public Employee(string empName,int salaryPerHour,int noOfWorkingHours)
        {
            _empID = _id++;
            _empName = empName;
            _salaryPerHour = salaryPerHour;
            _noOfWorkingHours = noOfWorkingHours;
            _netSalary = salaryPerHour * noOfWorkingHours;
            _departmentName = "Finance Dep.";
        }
        public override string ToString()
        {

            return $"EmployeeID: {_id} Info:\n" +
                $"Name: {_empName}\n" +
                $"SalaryPerHour: {_salaryPerHour}\n" +
                $"No.WorkingHours: {_noOfWorkingHours}\n" +
                $"NetSalary: {_netSalary}\n" +
                $"DepartmentName: {_departmentName}\n" +
                $"OrgnizationName: {Employee._OrgName}\n" +
                $"EmployeeType: {Employee._typeOfEmp}\n";
        }
    }
}
