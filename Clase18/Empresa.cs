using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clase18
{
    public class Empresa
    {
        private string Name { get; set; }
        private int EmployeeCount { get; set; }
        private decimal MonthlyIncome { get; set; }

        private decimal AnualIncome { get; set; }

        public decimal CalculateAnualIncome()
        {
            return MonthlyIncome * 12;
        }
        public Empresa()
        {
            Console.WriteLine("Ingrese el nombre de la empresa:");
            Console.WriteLine("Ingrese la cantidad de empleados:");
            Console.WriteLine("Ingrese el ingreso mensual:");
            AnualIncome = CalculateAnualIncome();
            Console.WriteLine($"El ingreso anual de {Name} es: {AnualIncome} teniendo {EmployeeCount} empleados" );
        }       

       






    }
}

