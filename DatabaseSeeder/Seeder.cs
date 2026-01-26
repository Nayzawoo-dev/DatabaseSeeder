using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseSeeder
{
    public class Seeder
    {
        public static void Seed(string Patch)
        {
            var workbook = new XLWorkbook(Patch);
            var worksheet = workbook.Worksheet("Customer");
            var row = worksheet.RangeUsed().RowsUsed().Skip(1);
            var customer = new List<Customer>();
            foreach(var item in row)
            {
                customer.Add(new Customer
                {
                    name = item.Cell(1).GetValue<string>(),
                    email = item.Cell(2).GetValue<string>(),
                });
            }
            var context = new AppDbContext();
            if (!context.customers.Any())
            {
                context.customers.AddRange(customer);
                context.SaveChanges();
            }
        }
    }
}
