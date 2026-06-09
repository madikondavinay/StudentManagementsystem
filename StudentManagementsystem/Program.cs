using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementsystem
{
    // Abstraction
    public abstract class College
    {
        public int CollegeId;
        public string CollegeName;

        public College(int collegeId, string collegeName)
        {
           this. CollegeId = collegeId;
            this.CollegeName = collegeName;
        }
        public void CollegeDisplay()
        {
            Console.WriteLine("College Id is: " + CollegeId);
            Console.WriteLine("College Name is: " + CollegeName);
        }
    }

    public class Student : College
    {
        public int StudentId;
        public string StudentName;
        public int StudentAge;


        private double fee; // Encapsulation

        public double Fee
        {
            get { return fee; }
            set
            {
                if (value > 0)
                    fee = value;
                else
                    Console.WriteLine("fee should be greater than 0");

            }
        }
        public Student(int studentId, string studentName, int studentAge, double fee) : base(101, "Sree Dattha College")

        {
            this.StudentId = studentId;
            this.StudentName = studentName;
            this.StudentAge = studentAge;
            this.Fee = fee;
        }

        public void StudentDisplay()
        {
            Console.WriteLine("Student Id is: " + StudentId);
            Console.WriteLine("Student Name is: " + StudentName);
            Console.WriteLine("Student Age is: " + StudentAge);
            Console.WriteLine("Student Fee is: " + Fee);
        }

        // Polymorphism
        public virtual void CalculateFee()
        {
            Console.WriteLine("Student Fee is Calculated");
        }
    }


        
    
    public class HostellerStudent : Student
    {
        public string HostelName;
        public int RoomNo;

        public HostellerStudent(int studentId, string studentName,
                                int studentAge, double fee,
                                string hostelName, int roomNo)
            : base(studentId, studentName, studentAge, fee)
        {
            HostelName = hostelName;
            RoomNo = roomNo;
        }

        public void HostellerDisplay()
        {
            Console.WriteLine("Hostel Name is: " + HostelName);
            Console.WriteLine("Room No is: " + RoomNo);
        }

        public override void CalculateFee()
        {
            Console.WriteLine("Hosteller Fee = Tuition Fee + Hostel Fee");
        }
    }
    public class DayScholarStudent : Student
    {
        public string Address;

        public DayScholarStudent(int studentId, string studentName,
                                 int studentAge, double fee,
                                 string address)
            : base(studentId, studentName, studentAge, fee)
        {
           this. Address = address;
        }

        public void DayScholarDisplay()
        {
            Console.WriteLine(" dayscholar student Address is: " + Address);
        }

        public override void CalculateFee()
        {
            Console.WriteLine("Day Scholar student  Fee = Tuition Fee ");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            HostellerStudent hs = new HostellerStudent(101, "Vinay", 21, 60000, "Boys Hostel", 205);
            DayScholarStudent ds = new DayScholarStudent(102, "Rahul", 22, 50000, "peddapalli");
            //Hosteller student details Display
            hs.CollegeDisplay();
            hs.StudentDisplay();
            hs.HostellerDisplay();
            hs.CalculateFee();
            //Daysscholar student details Display
            ds.CollegeDisplay();
            ds.StudentDisplay();
            ds.DayScholarDisplay();
            ds.CalculateFee();










        }
    }
}
