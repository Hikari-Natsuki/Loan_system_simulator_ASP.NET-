using Microsoft.AspNetCore.Mvc;
using PrestaYa.Developer.Service;
using PrestaYa.Developer.DTO;
using PrestaYa.Developer.Model;
using Microsoft.AspNetCore.Http.HttpResults;

namespace PrestaYa.Developer.Controller
{
    [ApiController]
    [Route("loan")]
    public class LoanController : ControllerBase
    {
        private readonly LoanService _loanServ;
        public LoanController(LoanService loanServ)
        {
            _loanServ = loanServ;
        }

        // CREATE
        [HttpPost("generate")]
        public async Task<IActionResult> create_loan([FromBody] LoanRegisterDTO loanDTO)
        {
            try
            {
                LoanModel loan = await _loanServ.create_loan(loanDTO);
                return Created("", loan);
            }
            catch (InvalidOperationException ioe)
            {
                return BadRequest(ioe.Message);
            }
            catch (Exception ex)
            {
                /*
                 * an error occurred while saving the entity changes. See the inner exception for details. 
                 * is because the phone lenght is > to phone lenght from database  
                */
                return StatusCode(500, $"Error creating loan: {ex.Message}");
            }
        }
        //GET 
        [HttpGet("{borrower_id}")]
        public async Task<IActionResult> get_loan(int borrower_id)
        {
            try
            {
                return Ok(await _loanServ.SearchLoans(borrower_id));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving loan: {ex.Message}");
            }
        }
    }
}
