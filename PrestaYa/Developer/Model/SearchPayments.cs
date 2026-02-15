namespace PrestaYa.Developer.Model
{
    public class SearchPayments
    {
        public int id_payment { get; set; }
        public int id_loan { get; set; }
        public int id_borrower { get; set; }
        public int id_lender { get; set; }
        public DateOnly payment_date { get; set; }
        public decimal payment_amount { get; set; }
    }
}
