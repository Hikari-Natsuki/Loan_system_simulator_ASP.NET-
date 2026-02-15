namespace PrestaYa.Developer.DTO
{
    public record LoanRegisterDTO(int id_lender, int id_borrower, decimal amount,
        int interest, int months)
    {
    }
}
