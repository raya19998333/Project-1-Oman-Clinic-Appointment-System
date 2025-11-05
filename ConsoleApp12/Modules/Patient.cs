using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12.Modules
{
    public class Patient
    {
        public int PatientID { get; set; }
        public string Name { get; set; }
        public string NationalID { get; set; }
        public string PhoneNumber { get; set; }

        public Patient(int id, string name, string nationalID, string phone)
        {
            PatientID = id;
            Name = name;
            NationalID = nationalID;
            PhoneNumber = phone;
        }
    }
}
