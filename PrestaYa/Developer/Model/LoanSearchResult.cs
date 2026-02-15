namespace PrestaYa.Developer.Model
{
    public class LoanSearchResult
    {
        public string borrower { get; set; } = string.Empty;
        public decimal amount { get; set; }
        public int interest { get; set; }
        public int months { get; set; }
        public decimal monthly_payment { get; set; }
        public DateTime start_date { get; set; }
        public decimal total_debt { get; set; }
        public decimal remaining_balance { get; set; }
        public string state { get; set; } = string.Empty;
    }
}
