# 🏥 Oman Clinic Appointment System  

## 📋 Project Overview  
This project is a **console-based appointment booking system** for a local clinic in Muscat.  
It allows clinic staff to manage patient registrations, doctor listings, and appointment scheduling.  
The system ensures **no double-booking for doctors** and uses **OOP concepts** with **in-memory storage (Lists)**.

---

## 📊 ERD Diagram  
Below is the **Entity Relationship Diagram (ERD)** created using ERDPlus:

![ERD Diagram](https://i.postimg.cc/KzBf7jyQ/erdplus-6.png)

---

## 🧮 Relational Schema  
This schema shows how entities are connected in the system:

![Relational Schema](https://i.postimg.cc/x1BFLWzz/erdplus-5.png)

---

## 🧩 Entities and Relationships  

### **Entities**
| Entity | Attributes | Description |
|--------|-------------|-------------|
| **Patient** | PatientID (PK), Name, NationalID (Unique), PhoneNumber | Stores patient details |
| **Doctor** | DoctorID (PK), Name, Specialty, PhoneNumber | Stores doctor details and specialties |
| **Appointment** | AppointmentID (PK), AppointmentDate, PatientID (FK), DoctorID (FK) | Links patients and doctors through appointments |

---

### **Relationships**
| Relationship Name | Entities | Min Cardinality | Max Cardinality | Description |
|--------------------|-----------|------------------|------------------|-------------|
| **Books** | Patient → Appointment | Mandatory | Many | A patient can book one or more appointments |
| **Handles** | Doctor → Appointment | Mandatory | Many | A doctor can handle one or more appointments |
| **BelongsTo** | Appointment → Doctor | Mandatory | One | Each appointment belongs to one doctor |

---


## 📁 Project Structure

OmanClinicAppointmentSystem  
│  
├── Modules  
│   ├── Patient.cs ............... Handles patient data and registration  
│   ├── Doctor.cs ................ Contains doctor info and specialties  
│   ├── Appointment.cs ........... Defines appointment scheduling structure  
│   ├── ClinicManager.cs ......... Core logic for booking, searching, and management  
│  
└── Program.cs ................... Main entry point (console menu and user interaction)


---

## ⚙️ Functionalities  

✅ Register new patients  
✅ Add new doctors  
✅ Search doctor by specialty  
✅ Book appointments (prevents double booking)  
✅ View appointments by patient  
✅ View all booked appointments  

---

## 🛠 Technologies Used  
- **Language:** C#  
- **IDE:** Visual Studio 2022  
- **Programming Paradigm:** Object-Oriented Programming (OOP)  
- **Data Storage:** In-memory (Lists)  
- **Validation:** Duplicate prevention and input checks  

---

## 🚀 How to Run  
1. Clone this repository.  
2. Open the project in **Visual Studio 2022**.  
3. Build and run the application.  
4. Follow the console menu options to interact with the system.  

---


## 🧪 Sample Console Output  

============================================<br>
Welcome to Oman Clinic Appointment System
Register New Patient

Add New Doctor

Search Doctor by Specialty

Book Appointment

View Patient Appointments

View All Appointments

Exit

yaml

---

## 📈 Future Enhancements  
- Add time slots to appointments  
- Store data in SQL Server  
- Develop a GUI version (WinForms or WPF)  
- Add login system for admin and patients  
- Generate appointment reports  

---

## 👩‍💻 Author  
**Raya Al Amri**  
Bachelor in Information Systems  
📍 Oman  

---

