using Microsoft.EntityFrameworkCore;
using PrestaYa.Developer.Data;
using PrestaYa.Developer.DTO;
using PrestaYa.Developer.Model;

namespace PrestaYa.Developer.Service
{
    public class PaymentService
    {
        private readonly AppDbContext _context;

        public PaymentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PaymentModel> pay_loan(PaymentDTO payDTO)
        {
            // Verify if the loan exists and is not already paid
            LoanModel? loan = await _context.LoanDB
                .FirstOrDefaultAsync(loanSearch => loanSearch.id_loan == payDTO.id_loan);

            // Check if the loan exists
            if (loan == null)
                throw new InvalidOperationException("Loan not found");

            // Verify if the payment amount is valid
            if (payDTO.amount <= 0)
                throw new InvalidOperationException("Invalid payment amount");

            // Check if the loan is already paid
            if (loan.state == "Paid")
                throw new InvalidOperationException("Loan already paid");

            // Check if the payment exceeds the remaining balance
            if (payDTO.amount > loan.remaining_balance)
                throw new InvalidOperationException("Payment exceeds remaining balance");

            // Change the remaining balance and state of the loan
            loan.remaining_balance -= payDTO.amount;
            if (loan.remaining_balance == 0) loan.state = "Paid";

            try
            {
                PaymentModel paymod = new PaymentModel(payDTO.id_loan, DateOnly.FromDateTime(DateTime.Now), payDTO.amount);
                
                _context.PaymentDB.Add(paymod);
                await _context.SaveChangesAsync();
                return paymod;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        //GET
        public async Task<List<SearchPayments>> search_payments(int id_loan)
        {
            var payments = await _context.SP
                .FromSqlRaw("" +
                    "EXEC sp_SearchPayments @id_loan = {0}", 
                    id_loan)
                .ToListAsync();
            return payments;
        }
    }
}
