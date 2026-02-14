using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance
{
    public class Transaction
    {
        public string Description { get; set; } 
        public decimal Amount { get; set; }     
        public string Type { get; set; }          
        public DateTime Date { get; set; }       

        public Transaction() { }

        public Transaction(string description, decimal amount, string type)
        {
            Description = description;
            Amount = amount;
            Type = type;
            Date = DateTime.Now;
        }

        public override string ToString()
        {
            string sign = Type == "Income" ? "+" : "-";
            return $"{Date:dd.MM.yyyy HH:mm} | {sign}{Amount:F2} | {Description}";
        }
    }
}
