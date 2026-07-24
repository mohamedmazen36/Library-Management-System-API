using LibraryAPIDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers
{
   // [Route("api/[controller]")]
    [Route("api/BookCopiesAPI")]

    [ApiController]
    [Authorize(Roles = "Employee")]

    public class BookCopiesAPIController : ControllerBase
    {

        [HttpGet("All", Name = "GetAllBookCopies")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //here we used StudentDTO
        public ActionResult<IEnumerable<BookCopyDto>> GetAllBookCopies() // Define a method to get all students.
        {
            //if (StudentDataSimulation.StudentsList.Count == 0) 
            //{
            //    return NotFound("No Students Found!");
            //}
            //return Ok(StudentDataSimulation.StudentsList); // Returns the list of students.
            List<BookCopyDto> BookCopyList = LibraryAPIBusinessLayer.BusinessLayer.BookCopies.GetAllBookCopies();

            if (BookCopyList.Count == 0)
            {
                return NotFound("No BookCopy Found!");
            }
            return Ok(BookCopyList); // Returns the list of students.

        }



        [HttpGet("{id}", Name = "GetBookCopyById")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<BookCopyDto> GetBookCopyById(int id)
        {

            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            //var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);
            //if (student == null)
            //{
            //    return NotFound($"Student with ID {id} not found.");
            //}
            LibraryAPIBusinessLayer.BusinessLayer.BookCopies BookCopy = LibraryAPIBusinessLayer.BusinessLayer.BookCopies.Find(id);

            if (BookCopy == null)
            {
                return NotFound($"BookCopy with ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            BookCopyDto BCDto = BookCopy.BCDto;

            //we return the DTO not the student object.
            return Ok(BCDto);

        }
        [HttpPost(Name = "AddNewBookCopies")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<BookCopyDto> AddNewBookCopies(BookCopyDto bookcopydto)
        {
            
                  if (bookcopydto == null ||
                        bookcopydto.BookID < 1 ||
                        string.IsNullOrEmpty(bookcopydto.Barcode) ||
                        (!string.IsNullOrEmpty(bookcopydto.ShelfNumber) && bookcopydto.ShelfNumber.Length > 50) ||
                        string.IsNullOrEmpty(bookcopydto.Status) ||
                        bookcopydto.CreatedAt == DateTime.MinValue)
                          {
                               return BadRequest("Invalid BookCopy data.");
                          }


            LibraryAPIBusinessLayer.BusinessLayer.BookCopies BookCopy = new LibraryAPIBusinessLayer.BusinessLayer.BookCopies(new BookCopyDto(bookcopydto.CopyID, bookcopydto.BookID, bookcopydto.Barcode, bookcopydto.ShelfNumber, bookcopydto.Status, bookcopydto.CreatedAt));
            BookCopy.Save();

            //BookCopy.CopyID = BookCopy.CopyID;
            bookcopydto.CopyID = BookCopy.CopyID;

            //  return CreatedAtRoute("GetBookCopyById", new { id = BookCopy.CopyID }, bookcopydto);
            return CreatedAtRoute("GetBookCopyById",  new { id = bookcopydto.CopyID },bookcopydto);

        }

        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdateBookCopies")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<BookCopyDto> UpdateBookCopies(int id, BookCopyDto updatedBookCopies)
        {
            
            if (updatedBookCopies == null ||
                        updatedBookCopies.BookID < 1 ||
                        string.IsNullOrEmpty(updatedBookCopies.Barcode) ||
                        (!string.IsNullOrEmpty(updatedBookCopies.ShelfNumber) && updatedBookCopies.ShelfNumber.Length > 50) ||
                        string.IsNullOrEmpty(updatedBookCopies.Status) ||
                        updatedBookCopies.CreatedAt == DateTime.MinValue)
            {
                return BadRequest("Invalid BookCopy data.");
            }


            LibraryAPIBusinessLayer.BusinessLayer.BookCopies bookCopies = LibraryAPIBusinessLayer.BusinessLayer.BookCopies.Find(id);


            if (bookCopies == null)
            {
                return NotFound($"BookCopy with ID {id} not found.");
            }


           

            bookCopies.BookID = updatedBookCopies.BookID;
            bookCopies.Barcode = updatedBookCopies.Barcode;
            bookCopies.ShelfNumber = updatedBookCopies.ShelfNumber;
            bookCopies.Status = updatedBookCopies.Status;
            bookCopies.CreatedAt = updatedBookCopies.CreatedAt;


            bookCopies.Save();

            //we return the DTO not the full student object.
            return Ok(bookCopies.BCDto);

        }

       

        [HttpDelete("{id}", Name = "DeleteBookCopies")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteBookCopies(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            

            if (LibraryAPIBusinessLayer.BusinessLayer.BookCopies.DeleteBookCopies(id))

                return Ok($"BookCopy with ID {id} has been deleted.");
            else
                return NotFound($"BookCopy with ID {id} not found. no rows deleted!");
        }

    }
}
