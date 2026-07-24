using LibraryAPIDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static LibraryAPIBusinessLayer.BusinessLayer;

namespace LibraryApi.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/FinesAPI")]

    [ApiController]
    [Authorize(Roles = "Employee")]
    public class FinesAPIController : ControllerBase
    {
        [HttpPost("Add", Name = "AddNewFine")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<FineDto> AddNewFine(FineDto fineDto)
        {
            if (fineDto == null ||
                fineDto.BorrowingID < 1 ||
                fineDto.LateDays < 0 ||
                fineDto.Amount < 0)
            {
                return BadRequest("Invalid Fine data.");
            }

            Fine fine = new Fine();

            fine.BorrowingID = fineDto.BorrowingID;
            fine.LateDays = fineDto.LateDays;
            fine.Amount = fineDto.Amount;
            fine.IsPaid = fineDto.IsPaid;
            fine.PaymentDate = fineDto.PaymentDate;

            if (fine.Save())
                return Ok(fine.FDto);

            return BadRequest("Failed to add Fine.");
        }
        [HttpPut("{id}", Name = "UpdateFine")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<FineDto> UpdateFine(int id, FineDto fineDto)
        {
            if (fineDto == null ||
                id != fineDto.FineID ||
                fineDto.BorrowingID < 1 ||
                fineDto.LateDays < 0 ||
                fineDto.Amount < 0)
            {
                return BadRequest("Invalid Fine data.");
            }

            Fine fine = Fine.Find(id);

            if (fine == null)
                return NotFound($"Fine with ID {id} not found.");

            fine.BorrowingID = fineDto.BorrowingID;
            fine.LateDays = fineDto.LateDays;
            fine.Amount = fineDto.Amount;
            fine.IsPaid = fineDto.IsPaid;
            fine.PaymentDate = fineDto.PaymentDate;

            if (fine.Save())
                return Ok(fine.FDto);

            return BadRequest("Failed to update Fine.");
        }


        [HttpGet("All", Name = "GetAllFines")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<FineDto>> GetAllFines()
        {
            List<FineDto> fines =
                LibraryAPIBusinessLayer.BusinessLayer.Fine.GetAllFines();

            if (fines.Count == 0)
                return NotFound("No Fines Found.");

            return Ok(fines);
        }

        [HttpGet("{id}", Name = "GetFineById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<FineDto> GetFineById(int id)
        {
            Fine fine = Fine.Find(id);

            if (fine == null)
                return NotFound($"Fine with ID {id} not found.");

            return Ok(fine.FDto);
        }
        [HttpDelete("{id}", Name = "DeleteFine")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteFine(int id)
        {
            Fine fine = Fine.Find(id);

            if (fine == null)
                return NotFound($"Fine with ID {id} not found.");

            if (Fine.DeleteFine(id))
                return Ok($"Fine with ID {id} has been deleted.");

            return BadRequest($"Failed to delete Fine with ID {id}.");
        }

    }
}
