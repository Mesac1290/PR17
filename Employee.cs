using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp42
{
    class Employee
    {
        public string Name { get; set; }
        public DateTime? Hiredate { get; set; }
        public EmploymentStatus Status { get; set; }

        public int GetYearsWorked()
        {
            if (Hiredate.HasValue)
            {
                int yearsWorked = DateTime.Now.Year - Hiredate.Value.Year;
                if (DateTime.Now < Hiredate.Value.AddYears(yearsWorked))
                {
                    yearsWorked--;
                }
                return yearsWorked;
            }
            return -1;
        }

        public override string ToString()
        {
            return $"{Name}, Дата приёма: {(Hiredate.HasValue ? Hiredate.Value.ToShortDateString() : "Нет данных")}, Статус: {Status}, Проработал: {GetYearsWorked()}";
        }
    }
}
