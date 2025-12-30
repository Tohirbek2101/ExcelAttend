using ExcelAttend.Domain.Models;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExcelAttend.Infrastructure.Data
{
    public class FileContext
    {
        public List<ExternalAttendance> ExternalAttendances { get; set; }
        public FileContext()
        {
            this.ExternalAttendances = new List<ExternalAttendance>();
            using var package = new ExcelPackage(new FileInfo("C:\\Users\\User\\Desktop\\Yangi\\fixed_attendance.xlsx"));
            var worksheet = package.Workbook.Worksheets[0];
            var rowCount = worksheet.Dimension.Rows;
            for (int row = 2; row <= rowCount; row++)
            {
                string enterDateText = worksheet.Cells[row, 3].Text;
                string exitDateText = worksheet.Cells[row, 4].Text;

                DateTime enterDate = DateTime.ParseExact(
                    enterDateText,
                    "dd.MM.yyyy hh:mm:ss tt",
                    CultureInfo.InvariantCulture
                );

                DateTime exitDate = DateTime.ParseExact(
                    exitDateText,
                    "dd.MM.yyyy hh:mm:ss tt",
                    CultureInfo.InvariantCulture
                );

                ExternalAttendances.Add(new ExternalAttendance()
                {
                    FullNameWithId = worksheet.Cells[row, 1].Text,
                    Email = worksheet.Cells[row, 2].Text,
                    EnterDate = enterDate,
                    ExitDate = exitDate,
                    Duration = int.Parse(worksheet.Cells[row, 5].Text),
                    IsHost = worksheet.Cells[row, 6].Text,
                    IsWaiting = worksheet.Cells[row, 7].Text,
                });
            }

        }
    }
}
