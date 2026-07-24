using LibraryAPIDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static LibraryAPIBusinessLayer.BusinessLayer;

namespace LibraryApi.Controllers
{
    [Route("api/BookAuthorsAPI")]
    [ApiController]
    [Authorize(Roles = "Employee")]

    public class BookAuthorsAPIController : ControllerBase
    {

        [HttpPost("AddBookAuthor")]
        public ActionResult AddNewBookAuthor(BookAuthorDto bookAuthorDto)
        {
            if (bookAuthorDto == null || bookAuthorDto.BookID <= 0 || bookAuthorDto.AuthorID <= 0)
            {
                return BadRequest("Invalid BookAuthor data.");
            }

            BooksAuthors bookAuthor = new BooksAuthors(bookAuthorDto);

            bool result = bookAuthor.Save();

            if (!result)
                return BadRequest("Failed to add BookAuthor.");

            return CreatedAtAction(
                nameof(GetBookAuthorById),
                new
                {
                    bookId = bookAuthorDto.BookID,
                    authorId = bookAuthorDto.AuthorID
                },
                bookAuthorDto);
            // return Ok(result);
        }
     

        [HttpGet("GetAll")]
        public ActionResult<List<BookAuthorDto>> GetAllBookAuthors()
        {
            List<BookAuthorDto> list = BooksAuthors.GetAllBookAuthors();

            if (list.Count == 0)
                return NotFound("No BookAuthors Found.");

            return Ok(list);
        }

        [HttpGet("GetById/{bookId}/{authorId}")]
        public ActionResult<BookAuthorDto> GetBookAuthorById(int bookId, int authorId)
        {
            BookAuthorDto bookAuthor = BooksAuthors.GetBookAuthorById(bookId, authorId);

            if (bookAuthor == null)
                return NotFound("BookAuthor Not Found.");

            return Ok(bookAuthor);
        }

        [HttpPut("Update/{oldBookId}/{oldAuthorId}")]
        public ActionResult UpdateBookAuthor(int oldBookId, int oldAuthorId, BookAuthorDto bookAuthorDto)
        {
            if (bookAuthorDto == null)
                return BadRequest("Invalid BookAuthor data.");

            if (BooksAuthors.UpdateBookAuthor(oldBookId, oldAuthorId, bookAuthorDto))
                return Ok("BookAuthor Updated Successfully.");

            return NotFound("BookAuthor Not Found.");
        }

        [HttpDelete("Delete/{bookId}/{authorId}")]
        public ActionResult DeleteBookAuthor(int bookId, int authorId)
        {
            if (BooksAuthors.DeleteBookAuthor(bookId, authorId))
                return Ok("BookAuthor Deleted Successfully.");

            return NotFound("BookAuthor Not Found.");
        }
    }
}