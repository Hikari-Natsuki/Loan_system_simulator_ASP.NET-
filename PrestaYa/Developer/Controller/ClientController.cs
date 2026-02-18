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
        public async Task<IActionResult> register_client([FromBody] ClientDTO cliDTO)
        {
            try
            {
                ClientModel cliModel = await _cliService.register_client(cliDTO);
                return Created("", cliModel);
            }
            catch (InvalidOperationException ioe)
            {
                return BadRequest(ioe.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        //GET
        [HttpGet("get/{id_client}")]
        public async Task<IActionResult> get_client(int id_client)
        {
            try
            {
                ClientModel? cliModel = await _cliService.get_client(id_client);
                if (cliModel == null)
                {
                    return NotFound("Client not found");
                }

                return Ok(cliModel);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        //PATCH
        [HttpPatch("edit/{id_client}")]
        public async Task<IActionResult> edit_client(int id_client, [FromBody] ClientDTO cliDTO)
        {
            try
            {
                ClientModel cliModel = await _cliService.edit_client(id_client, cliDTO);
                return Ok(cliModel);
            }
            catch (InvalidOperationException ioe)
            {
                return BadRequest(ioe.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");

            }
        }

        //DELETE
        [HttpDelete("delete/{id_client}")]
        public async Task<IActionResult> delete_client(int id_client)
        {
            try
            {
                await _cliService.delete_client(id_client);
                return Ok("Client removed");
            }
            catch (InvalidOperationException ioe)
            {
                return NotFound(ioe.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500,$"Internal server error: {ex.Message}");
            }
        }
    }
}
