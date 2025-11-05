using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12.Modules
{
    public class ClinicManager
    {
        private List<Patient> patients = new();
        private List<Doctor> doctors = new();
        private List<Appointment> appointments = new();
        private int nextPatientID = 1, nextDoctorID = 1, nextAppointmentID = 1;

        // Register New Patient
        public void RegisterPatient()
        {
            Console.Write("Enter Patient Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter National ID: ");
            string nationalID = Console.ReadLine();
            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine();

            if (patients.Any(p => p.NationalID == nationalID))
            {
                Console.WriteLine("❌ Patient already exists!");
                return;
            }

            patients.Add(new Patient(nextPatientID++, name, nationalID, phone));
            Console.WriteLine("✅ Patient registered successfully!");
        }

        // Add Doctor
        public void AddDoctor()
        {
            Console.Write("Enter Doctor Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Specialty: ");
            string specialty = Console.ReadLine();
            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine();

            doctors.Add(new Doctor(nextDoctorID++, name, specialty, phone));
            Console.WriteLine("✅ Doctor added successfully!");
        }

        // Search Doctor by Specialty
        public void SearchDoctorBySpecialty()
        {
            Console.Write("Enter Specialty to search: ");
            string specialty = Console.ReadLine();

            var found = doctors.Where(d => d.Specialty.Equals(specialty, StringComparison.OrdinalIgnoreCase)).ToList();
            if (found.Count == 0)
                Console.WriteLine("⚠️ No doctors found.");
            else
            {
                Console.WriteLine("\n🔎 Doctors Found:");
                foreach (var d in found)
                    Console.WriteLine($"- {d.Name} | Phone: {d.PhoneNumber}");
            }
        }

        // Book Appointment
        public void BookAppointment()
        {
            Console.Write("Enter Patient National ID: ");
            string nid = Console.ReadLine();
            var patient = patients.FirstOrDefault(p => p.NationalID == nid);
            if (patient == null)
            {
                Console.WriteLine("❌ Patient not found!");
                return;
            }

            Console.Write("Enter Doctor Name: ");
            string doctorName = Console.ReadLine();
            var doctor = doctors.FirstOrDefault(d => d.Name.Equals(doctorName, StringComparison.OrdinalIgnoreCase));
            if (doctor == null)
            {
                Console.WriteLine("❌ Doctor not found!");
                return;
            }

            Console.Write("Enter Appointment Date (dd/mm/yyyy): ");
            DateTime date = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);

            if (appointments.Any(a => a.Doctor == doctor && a.AppointmentDate == date))
            {
                Console.WriteLine("❌ Doctor already booked on that date!");
                return;
            }

            appointments.Add(new Appointment(nextAppointmentID++, date, patient, doctor));
            Console.WriteLine("✅ Appointment booked successfully!");
        }

        // View Patient Appointments
        public void ViewPatientAppointments()
        {
            Console.Write("Enter Patient National ID: ");
            string nid = Console.ReadLine();
            var patient = patients.FirstOrDefault(p => p.NationalID == nid);

            if (patient == null)
            {
                Console.WriteLine("❌ Patient not found!");
                return;
            }

            var list = appointments.Where(a => a.Patient == patient).ToList();
            if (list.Count == 0)
                Console.WriteLine("⚠️ No appointments found for this patient.");
            else
            {
                Console.WriteLine($"\n📋 Appointments for {patient.Name}:");
                foreach (var a in list)
                    Console.WriteLine($"- Date: {a.AppointmentDate:dd/MM/yyyy} | Doctor: {a.Doctor.Name} | Specialty: {a.Doctor.Specialty}");
            }
        }

        // View All Appointments
        public void ViewAllAppointments()
        {
            if (appointments.Count == 0)
            {
                Console.WriteLine("⚠️ No appointments booked yet.");
                return;
            }

            Console.WriteLine("\n📅 All Booked Appointments:");
            foreach (var a in appointments)
                Console.WriteLine($"- Patient: {a.Patient.Name} | Doctor: {a.Doctor.Name} | Date: {a.AppointmentDate:dd/MM/yyyy} | Specialty: {a.Doctor.Specialty}");
        }
    }
}
