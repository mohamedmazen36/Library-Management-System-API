using LibraryAPIDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static LibraryAPIBusinessLayer.BusinessLayer;
using static LibraryAPIDataAccessLayer.DataAccess;

namespace LibraryApi.Controllers
{
   // [Route("api/[controller]")]
    [Route("api/BorrowingsAPI")]

    [ApiController]
    public class BorrowingsAPIController : ControllerBase
    {

        [Authorize(Roles = "Member,Employee")]
        // Borrow Book
        [HttpPost("Borrow", Name = "BorrowBook")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<BorrowingDto> BorrowBook(BorrowingDto borrowingDto)
        {
            if (borrowingDto == null ||
                borrowingDto.MemberID < 1 ||
                borrowingDto.CopyID < 1 ||
                borrowingDto.EmployeeID < 1)
            {
                return BadRequest("Invalid Borrowing data.");
            }

            LibraryAPIBusinessLayer.BusinessLayer.Borrowing borrowing =
                new LibraryAPIBusinessLayer.BusinessLayer.Borrowing();

            borrowing.MemberID = borrowingDto.MemberID;
            borrowing.CopyID = borrowingDto.CopyID;
            borrowing.EmployeeID = borrowingDto.EmployeeID;

            if (borrowing.Save())
            {
                return Ok(borrowing.BDto);
            }

            return BadRequest("Borrowing failed.");
        }

        [Authorize(Roles = "Member,Employee")]
        [HttpPut("Return/{id}", Name = "ReturnBook")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult ReturnBook(int id)
        {
            if (id < 1)
                return BadRequest("Invalid Borrowing ID.");

            if (LibraryAPIBusinessLayer.BusinessLayer.Borrowing.ReturnBook(id))
                return Ok("Book returned successfully.");

            return NotFound($"Borrowing with ID {id} not found.");
        }

        [Authorize(Roles = "Employee")]

        [HttpGet("All", Name = "GetAllBorrowings")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<BorrowingDto>> GetAllBorrowings()
        {
            List<BorrowingDto> Borrowings =
                LibraryAPIBusinessLayer.BusinessLayer.Borrowing.GetAllBorrowings();

            if (Borrowings.Count == 0)
                return NotFound("No Borrowings Found.");

            return Ok(Borrowings);
        }
        [Authorize(Roles = "Employee")]

        [HttpGet("{id}", Name = "GetBorrowingById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<BorrowingDto> GetBorrowingById(int id)
        {
            Borrowing borrowing = LibraryAPIBusinessLayer.BusinessLayer.Borrowing.Find(id);

            if (borrowing == null)
                return NotFound($"Borrowing with ID {id} not found.");

            return Ok(borrowing.BDto);
        }


        [Authorize(Roles = "Employee")]

        [HttpGet("Member/{MemberID}", Name = "GetBorrowingsByMember")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<BorrowingDto>> GetBorrowingsByMember(int MemberID)
        {
            List<BorrowingDto> Borrowings =
                LibraryAPIBusinessLayer.BusinessLayer.Borrowing.GetBorrowingsByMember(MemberID);

            if (Borrowings.Count == 0)
                return NotFound($"No Borrowings found for Member ID {MemberID}");

            return Ok(Borrowings);
        }
        [Authorize(Roles = "Employee")]
        [HttpGet("Active", Name = "GetActiveBorrowings")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<BorrowingDto>> GetActiveBorrowings()
        {
            List<BorrowingDto> Borrowings =
                LibraryAPIBusinessLayer.BusinessLayer.Borrowing.GetActiveBorrowings();

            if (Borrowings.Count == 0)
                return NotFound("No Active Borrowings Found.");

            return Ok(Borrowings);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Employee")]
        public ActionResult DeleteBorrowing(int id)
        {
            if (Borrowings.DeleteBorrowing(id))
                return Ok("Borrowing Deleted Successfully.");

            return NotFound("Borrowing Not Found.");
        }
    }
}
