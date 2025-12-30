using ExcelAttend.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExcelAttend.Application.Service
{
    public class ExternalAttndanceService
    {
        public FileContext myExcelFile { get; set; }
        public ExternalAttndanceService()
        {
            myExcelFile = new FileContext();
        }
        public void Ekrangachiqarish()
        {
            Console.WriteLine("EXCEL RO'YXATI");
                       foreach(var item in myExcelFile.ExternalAttendances)
            {
                Console.WriteLine($"{item.FullNameWithId} {item.Email} {item.EnterDate} {item.ExitDate} {item.Duration} {item.IsHost} {item.IsWaiting}");
            }
        }
    }
}
