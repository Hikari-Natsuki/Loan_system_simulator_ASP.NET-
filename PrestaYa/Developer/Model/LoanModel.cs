using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.OpenApi.Models;

namespace PrestaYa.Developer.Model
{
    [Table("Loans")]
    public class LoanModel
    {
        //Attibutes with getters and setters
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id_loan { get; set; } = 0;
        public int id_lender { get; set; } = 0;
        public int id_borrower { get; set; } = 0;
        public decimal amount { get; set; } = 0;
        public int interest { get; set; } = 0;
        public int months { get; set; } = 0;
        public decimal monthly_payment { get; set; } = 0;
        public DateOnly start_date { get; set; }
        public decimal total_debt { get; set; } = 0;
        public decimal remaining_balance { get; set; } = 0;
        public string state { get; set; } = string.Empty;

        public LoanModel(int id_lender, int id_borrower, decimal amount, 
            int interest, int months,decimal monthly_payment ,DateOnly start_date, decimal total_debt, 
            decimal remaining_balance, string state)
        {
            this.id_lender = id_lender;
            this.id_borrower = id_borrower;
            this.amount = amount;
            this.interest = interest;
            this.months = months;
            this.monthly_payment = monthly_payment;
            this.start_date = start_date;
            this.total_debt = total_debt;
            this.remaining_balance = remaining_balance;
            this.state = state;
        }

        public LoanModel() { }
    }
}
