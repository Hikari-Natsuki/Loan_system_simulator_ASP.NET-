using Microsoft.EntityFrameworkCore;
using PrestaYa.Developer.Data;
using PrestaYa.Developer.DTO;
using PrestaYa.Developer.Model;
namespace PrestaYa.Developer.Service
{
    public class LoanService
    {
        private readonly AppDbContext _context;

        public LoanService(AppDbContext context)
        {
            _context = context;
        }

        //CREATE
        public async Task<LoanModel> create_loan(LoanRegisterDTO loanDTO)
        {
            // Validate input parameters
            if (loanDTO.amount <= 0 || loanDTO.interest < 0 || loanDTO.months <= 0)
            {
                throw new InvalidOperationException("Invalid loan parameters");
            }

            decimal total_debt = loanDTO.amount + (loanDTO.interest / 100m) * loanDTO.amount;
            decimal monthly_payment = total_debt / loanDTO.months;

            try
            {
                //Create object
                LoanModel loanMod = new LoanModel(
                    loanDTO.id_lender, 
                    loanDTO.id_borrower, 
                    loanDTO.amount,
                    loanDTO.interest, 
                    loanDTO.months, 
                    monthly_payment, 
                    DateOnly.FromDateTime(DateTime.Now),
                    total_debt, 
                    total_debt, 
                    "PENDING"
                );

                _context.LoanDB.Add(loanMod);
                await _context.SaveChangesAsync();

                return loanMod;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating loan: " + ex.Message);
            }
        }

        // GET - USE DE PROCEDURE TO GET LOANS BY BORROWER AND LENDER
        public async Task<List<LoanSearchResult>> SearchLoans(int borrower_id)
        {
            var loans = await _context.LSR
                .FromSqlRaw(
                    "EXEC sp_SearchLoans @id_borrower = {0}",
                    borrower_id)
                .ToListAsync();

            return loans;
        }
    }
}
