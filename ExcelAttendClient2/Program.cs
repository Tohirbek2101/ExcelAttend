using ExcelAttend.Application.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExcelAttend.Client
{
    public class Program
    {
        public ExternalAttndanceService externalAttndanceService { get; set; }
        public StudentAttendServices studentAttendServices { get; set; }
        public Program()
        {
            this.externalAttndanceService = new ExternalAttndanceService();
            this.studentAttendServices = new StudentAttendServices();
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hush kelibsiz!");
            var program = new Program();
            program.Run();
        }
        public void Run()
        {
            bool isRunning = false;
            while (!isRunning)
            {
                isRunning = true;
                Console.WriteLine("Tanlang");
                Console.WriteLine("1. Excel ro'yxatini ko'rish");
                Console.WriteLine("2. Student ro'yxatini ko'rish");
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        externalAttndanceService.Ekrangachiqarish();
                        break;
                    case "2":
                        studentAttendServices.Ekrangachiqarish();
                        break;
                    default:
                        Console.WriteLine("Noto'g'ri tanlov, qayta urinib ko'ring.");
                        isRunning = true;
                        break;
                }
            }
        }
    }
}
