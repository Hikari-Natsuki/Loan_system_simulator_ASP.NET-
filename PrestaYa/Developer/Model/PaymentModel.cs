using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrestaYa.Developer.Model
{
    [Table("Payments")]
    public class PaymentModel
    {
        // Attibutes with getters and setters
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id_payment { get; set; } = 0;
        public int id_loan { get; set; } = 0;
        public DateOnly payment_date { get; set; }
        public decimal payment_amount { get; set; } = 0;

        // Constructor
        public PaymentModel(int id_loan, DateOnly payment_date, decimal payment_amount)
        {
            this.id_loan = id_loan;
            this.payment_date = payment_date;
            this.payment_amount = payment_amount;
        }

        public PaymentModel() { }
    }
}
