using ExcelAttend.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExcelAttend.Application.Service
{
    public class StudentAttendServices
    {
        public DbContext myDbContext { get; set; }
        public StudentAttendServices()
        {
            myDbContext = new DbContext();
        }
        public void Ekrangachiqarish()
        {
            Console.WriteLine("STUDENT RO'YXATI");
            foreach (var item in myDbContext.StudentAttendances)
            {
                Console.WriteLine($"ID: {item.Id} Ism: {item.FirstName} Familiya: {item.LastName} Email:{item.Email} Kirgan vaqti: {item.FirstEntryTime} Chiqib ketgan vaqti: {item.LastExitTime} Qatnashgan vaqti: {item.ParticipationMinutes}");
            }
        }
    }
}
