using CrimeReportingSystem.BLL;
using CrimeReportingSystem.Models;
using CrimeReportingSystem.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrimeReportingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                HomePage home =
      new HomePage();

                home.Start();
            }
 
            catch (Exception ex)
            {
                Console.ForegroundColor =
                    ConsoleColor.Red;

                Console.WriteLine(
                    "System Error: " +
                    ex.Message);

                Console.ResetColor();
            }
        }
    }
}
 