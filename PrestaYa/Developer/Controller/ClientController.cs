using Microsoft.AspNetCore.Mvc;
using PrestaYa.Developer.DTO;
using PrestaYa.Developer.Model;
using PrestaYa.Developer.Service;

namespace PrestaYa.Developer.Controller
{
    [ApiController]
    [Route("client")]
    public class ClientController : ControllerBase
    {
        // Dependency injection of the ClientService to handle business logic related to clients
        private readonly ClientService _cliService;
        // Constructor that takes a ClientService and assigns it to the private field
        public ClientController(ClientService cliService)
        {
            _cliService = cliService;
        }

        //CREATE 
        [HttpPost("register")]
        public async Task <IActionResult> register_client([FromBody] ClientDTO cliDTO)
        {
            try
            {
                ClientModel cliModel = await _cliService.register_client(cliDTO);
                return Created("", cliModel);
            }
            catch(InvalidOperationException ioe)
            {
                return BadRequest(ioe.Message);
            } 
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
