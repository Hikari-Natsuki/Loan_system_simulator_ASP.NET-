using Microsoft.EntityFrameworkCore;
using PrestaYa.Developer.Data;
using PrestaYa.Developer.DTO;
using PrestaYa.Developer.Model;

namespace PrestaYa.Developer.Service
{
    public class ClientService
    {
        // Dependency injection of the AppDbContext to interact with the database
        private readonly AppDbContext _context;

        // Constructor that takes an AppDbContext and assigns it to the private field
        public ClientService(AppDbContext context)
        {
            _context = context;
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
    }
}
