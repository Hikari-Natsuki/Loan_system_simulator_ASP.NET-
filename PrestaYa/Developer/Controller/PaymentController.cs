using Microsoft.AspNetCore.Mvc;
using PrestaYa.Developer.DTO;
using PrestaYa.Developer.Model;
using PrestaYa.Developer.Service;

namespace PrestaYa.Developer.Controller
{
    [ApiController]
    [Route("payment")]
    public class PaymentController : ControllerBase
    {
        private readonly PaymentService _payServ;
        public PaymentController(PaymentService payServ)
        {
            _payServ = payServ;
        }

        //POST 
        [HttpPost("pay")]
        public async Task<IActionResult> pay_loan([FromBody] PaymentDTO payDTO)
        {
            try
            {
                PaymentModel payment = await _payServ.pay_loan(payDTO);
                return Created("", payment);
            }
            catch (InvalidOperationException ioe)
            {
                return BadRequest(ioe.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error processing payment: {ex.Message}");
            }
        }

        //GET
        [HttpGet("{id_loan}")]
        public async Task<IActionResult> search_payments(int id_loan)
        {
            try
            {
                return Ok(await _payServ.search_payments(id_loan));
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(500, $"Error retrieving payments: {ex.Message}");
            }
        }
    }
}
