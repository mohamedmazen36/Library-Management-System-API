using LibraryAPIDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static LibraryAPIBusinessLayer.BusinessLayer;

namespace LibraryApi.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/ReservationsAPI")]

    [ApiController]
    public class ReservationsAPIController : ControllerBase
    {
        [Authorize(Roles = "Member,Employee")]

        // Reserve Book
        [HttpPost("Reserve", Name = "ReserveBook")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<ReservationDto> ReserveBook(ReservationDto reservationDto)
        {
            if (reservationDto == null ||
                reservationDto.MemberID < 1 ||
                reservationDto.BookID < 1)
            {
                return BadRequest("Invalid Reservation data.");
            }

            LibraryAPIBusinessLayer.BusinessLayer.Reservation reservation =
                new LibraryAPIBusinessLayer.BusinessLayer.Reservation();

            reservation.MemberID = reservationDto.MemberID;
            reservation.BookID = reservationDto.BookID;

            if (reservation.Save())
            {
                return Ok(reservation.RDto);
            }

            return BadRequest("Reservation failed.");
        }

        [Authorize(Roles = "Member,Employee")]

        [HttpPut("Cancel/{id}", Name = "CancelReservation")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult CancelReservation(int id)
        {
            if (id < 1)
                return BadRequest("Invalid Reservation ID.");

            if (LibraryAPIBusinessLayer.BusinessLayer.Reservation.CancelReservation(id))
                return Ok("Reservation cancelled successfully.");

            return NotFound($"Reservation with ID {id} not found.");
        }
        [Authorize(Roles = "Employee")]

        [HttpGet("All", Name = "GetAllReservations")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ReservationDto>> GetAllReservations()
        {
            List<ReservationDto> Reservations =
                LibraryAPIBusinessLayer.BusinessLayer.Reservation.GetAllReservations();

            if (Reservations.Count == 0)
                return NotFound("No Reservations Found.");

            return Ok(Reservations);
        }
        [Authorize(Roles = "Employee")]

        [HttpGet("{id}", Name = "GetReservationById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ReservationDto> GetReservationById(int id)
        {
            Reservation reservation = LibraryAPIBusinessLayer.BusinessLayer.Reservation.Find(id);

            if (reservation == null)
                return NotFound($"Reservation with ID {id} not found.");

            return Ok(reservation.RDto);
        }

        //[Authorize(Roles = "Employee")]
        [Authorize(Roles = "Member,Employee")]
        [HttpGet("Member/{MemberID}", Name = "GetReservationsByMember")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ReservationDto>> GetReservationsByMember(int MemberID)
        {
            List<ReservationDto> Reservations =
                LibraryAPIBusinessLayer.BusinessLayer.Reservation.GetReservationsByMember(MemberID);

            if (Reservations.Count == 0)
                return NotFound($"No Reservations found for Member ID {MemberID}");

            return Ok(Reservations);
        }
        [Authorize(Roles = "Employee")]
        [HttpGet("Active", Name = "GetActiveReservations")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ReservationDto>> GetActiveReservations()
        {
            List<ReservationDto> Reservations =
                LibraryAPIBusinessLayer.BusinessLayer.Reservation.GetActiveReservations();

            if (Reservations.Count == 0)
                return NotFound("No Active Reservations Found.");

            return Ok(Reservations);
        }
        [Authorize(Roles = "Employee")]
        [HttpDelete("{id}")]
        public ActionResult DeleteReservation(int id)
        {
            if (Reservation.DeleteReservation(id))
                return Ok($"Reservation with ID {id} deleted successfully.");

            return NotFound($"Reservation with ID {id} not found.");
        }
    }
}
