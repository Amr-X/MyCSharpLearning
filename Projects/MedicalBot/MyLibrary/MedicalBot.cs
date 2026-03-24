using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLibrary
{
    public class MedicalBot
    {
        // All this Magic strings could be handled with a map or something even a simple array
        // But currently I don't know how

        // Static Fields
        private const string _BotName = "Bob";
        public static string GetBotName() {  return _BotName; }

        public static string PrescribewMedicatoin(Patient patient)
        {
            string medication = "";

            string patientSymptom = patient.GetSymptom().ToLower();
            string medicalHistory = patient.GetMedicalHistory().ToLower();

            string prescribtion = "";

            if(patientSymptom == "headache")
                medication = "ibuprofen";

            else if (patientSymptom == "skin rashes")
                medication = "diphenhydramine";

            else if (patientSymptom == "dizziness")
            {
                if(medicalHistory == "diabetes")
                    medication = "metformin";
                else
                    medication = "dimenhydrinate";
            }

            if(medication == "")
            {
                return prescribtion;
            }

            int dosage = GetDosage();
            prescribtion = $"Medication: {medication}.\nDosage: {dosage}Mg.\n";
            

            // Local Function - Instead of other dedicated private helper function
            int GetDosage()
            {
                int patientAge = patient.GetAge();
                int result = 0;
                if(medication == "ibuprofen")
                {
                    if (patientAge < 18) result = 400;
                    else result =  800;
                }else if(medication == "diphenhydramine")
                {
                    if (patientAge < 18) result = 50;
                    else result = 300;
                }else if(medication == "metformin")
                {
                    result = 500;
                }
                return result;
            }
            // static int GetDosage(Patient p, string medicatoin);

            return prescribtion;
        }
    }
}
