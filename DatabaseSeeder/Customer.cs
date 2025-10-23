using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseSeeder
{
    [Table("Customer")]
    public class Customer
    {
        public int Id { get; set; }
        public string name { get; set;}
        public string email { get; set;}

    }
}
