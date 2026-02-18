using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using PrestaYa.Developer.Data;
using PrestaYa.Developer.DTO;
using PrestaYa.Developer.Model;

namespace PrestaYa.Developer.Service
{
    public class ClientService
    {
        // Dependency injection of the AppDbContext to interact with the database
        private readonly AppDbContext _context;
        private readonly LoanService _loanService;

        // Constructor that takes an AppDbContext and assigns it to the private field
        public ClientService(AppDbContext context, LoanService loanService)
        {
            _context = context;
            _loanService = loanService;
        }

        public async Task<ClientModel> register_client(ClientDTO cliDTO)
        {
            // Check if the client already exists
            if(await _context.ClientDB.AnyAsync(cliDB => cliDB.ssn == cliDTO.ssn || cliDB.email == cliDTO.email ||
                                                cliDB.phone == cliDTO.phone))
            {
                throw new InvalidOperationException("Client already exists");
            }
            if (cliDTO.phone.Length > 10)
            {
                throw new InvalidOperationException("Phone number must be 11 digits or less");
            }

            //try - catch ;p - mejor prevenir que lamentar
            try
            {
                // Create a object of ClientModel
                ClientModel cliModel = new ClientModel(cliDTO.ssn, cliDTO.name, cliDTO.phone, cliDTO.email, 0);

                // Add the new client to the database and save changes
                _context.ClientDB.Add(cliModel);

                // Save the changes to the database asynchronously
                await _context.SaveChangesAsync();

                return cliModel;
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        // GET
        public async Task<ClientModel> get_client(int id_client) =>
            await _context.ClientDB.FindAsync(id_client);

        // PATCH 
        public async Task<ClientModel> edit_client(int id_client, ClientDTO cliDTO)
        {
            // find the client by id
            ClientModel? cliModel = await _context.ClientDB.FindAsync(id_client) 
                ?? throw new InvalidOperationException("Client not found");
            
            // Update the client properties with the values from the DTO if they are not null
            try
            {
                if (cliDTO.ssn != null)
                    cliModel.ssn = cliDTO.ssn;
                
                if (cliDTO.name != null)
                    cliModel.name = cliDTO.name;
                
                if (cliDTO.phone != null)
                    cliModel.phone = cliDTO.phone;
                
                if (cliDTO.email != null)
                    cliModel.email = cliDTO.email;
                
                _context.ClientDB.Update(cliModel);
                await _context.SaveChangesAsync();

                return cliModel;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }
        }

        // DELETE
        public async Task delete_client(int id_client)
        {
            ClientModel? cliMode = await _context.ClientDB.FindAsync(id_client)
                ?? throw new InvalidOperationException("Client not found");

            // Get a list of loans for the client using the LoanService
            List<LoanSearchResult> loanModel = await _loanService.SearchLoans(id_client);

            // Check if there are any loans with a "PENDING" state
            bool hasPendingLoans = loanModel.Any(loanSC => loanSC.state == "PENDING");

            if (hasPendingLoans)
            {
                throw new Exception("Client has active loans, cannot be deleted");
            }

            _context.ClientDB.Remove(cliMode);
            await _context.SaveChangesAsync();

        }
    }
}
