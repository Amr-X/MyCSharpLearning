using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace MyLibrary
{
    public class Patient
    {
        private string _name;
        private int _age;
        private string _gender;
        private string _medicalHistory;
        private string _symptomCode;
        // private string _prescription; Sorry this feels wrong
        // Why would a patient hold his prescription?

        public string GetName() {  return _name; }
        public int GetAge() { return _age; }
        public string GetGender() { return _gender; }
        public string GetMedicalHistory() { return _medicalHistory; }
        public string GetSymptom() {
            if (_symptomCode == "s1") return "Headache";
            if (_symptomCode == "s2") return "Sking rashes";
            if (_symptomCode == "s3") return "Dizziness";
            return null;

        }

        // Setters

        // Try pattern - Or throwing exceptions
        public bool SetName(string name,out string errorMessage) {
            // name can't be null or ""
            if(name == null)
            {
                errorMessage = "Name provided mustn't be null.";
                return false;
            }
            if(name.Length <= 2)
            {
                errorMessage = "Name provided must be more than 2 character long.";
                return false;
            }
            errorMessage = string.Empty;

            _name = name;
            return true;
        }

        public bool SetAge(int age, out string errorMessage)
        {
            if(age < 0 || age > 100)
            {
                errorMessage = "Age provided must be between 0 and 100 (inclusive).";
                return false;
            }
            errorMessage = string.Empty;
            _age = age;
            return true;
        }
        public bool SetGender(string gender, out string errorMessage)
        {
            if (gender == null)
            {
                errorMessage = "Gender provided mustn't be null.";
                return false;
            }
            gender = gender.ToLower();
            if (gender == "male" || gender == "female" || gender == "other")
            {
                _gender = gender;
                errorMessage = string.Empty;
                return true;
            }
            errorMessage = "Gender provided can only be male,female or other.";
            return false;
        }
        public void SetMedicalHistory(string medicalHistory)
        {
            _medicalHistory = medicalHistory;
        }
        public bool SetSymptomCode(string symptomCode, out string errorMessage)
        {
            if (symptomCode == null)
            {
                errorMessage = "SymptomCode mustn't be null.";
                return false;
            }
            symptomCode = symptomCode.ToLower();
            if(symptomCode == "s1" || symptomCode == "s2" || symptomCode == "s3")
            {
                errorMessage = string.Empty;
                _symptomCode = symptomCode;
                return true;
            }
            errorMessage = "SymptomCode must be s1,s2 or s3.";
            return false;
        }
        public void FillDetails()
        {
            Console.WriteLine("****Enter your details****");

            while (true)
            {
                Console.WriteLine("Enter Patient Name: ");
                if (SetName(Console.ReadLine(), out string err))
                    break;
                else Console.WriteLine(err);
            }

            while (true)
            {
                Console.WriteLine("Enter Patient Age (0-100): ");

                if (int.TryParse(Console.ReadLine(), out int age))
                {
                    if (SetAge(age, out string err))
                        break;
                    else
                        Console.WriteLine(err);
                }
                else Console.WriteLine("Age must be numric value");
            }
            while (true)
            {
                Console.WriteLine("Enter Patient Gender (Male,Female,Other):");
                if (SetGender(Console.ReadLine(), out string err))
                    break;
                else
                    Console.WriteLine(err);
            }

            // Any non-sense could be entered
            Console.WriteLine("Enter Medical History. Eg: Dibetes.Press Enter for None:");
            SetMedicalHistory(Console.ReadLine());

            Console.WriteLine($"Welcome, {GetName()},{GetAge()}");
            Console.WriteLine("Which of the following symptoms do you have:");
            Console.WriteLine("S1.Headache");
            Console.WriteLine("S2.Skin rashes");
            Console.WriteLine("S3.Dizziness");

            Console.WriteLine("Enter the symptom code from above list (S1,S2 or S3):");
            while (true)
            {
                if (SetSymptomCode(Console.ReadLine(), out string err))
                    break;
                else
                    Console.WriteLine(err);
            }
        }
    }
}
