using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лаб1.models
{
    public class Employee
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public DateTime HireDate { get; set; }
        public DateTime? VacationStart { get; set; }
        public DateTime? VacationEnd { get; set; }
        public Employee(string name, string position, DateTime hireDate)
        {
            Name = name;
            Position = position;
            HireDate = hireDate;
            VacationStart = null;
            VacationEnd = null;
        }
        public bool IsOnVacation
        {
            get
            {
                if (VacationStart == null || VacationEnd == null)
                {
                    return false;
                }

                var now = DateTime.Now;
                var start = VacationStart.Value.Date;

                var end = VacationEnd.Value.Date.AddDays(1).AddTicks(-1);

                return now >= start && now <= end;
            }
        }
    }
}