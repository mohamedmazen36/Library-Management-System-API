using LibraryAPIDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers
{
   // [Route("api/[controller]")]
    [Route("api/BooksAPI")]

    [ApiController]
    [Authorize(Roles = "Employee")]

    public class BooksAPIController : ControllerBase
    {


        [HttpGet("All", Name = "GetAllBooks")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //here we used StudentDTO
        public ActionResult<IEnumerable<BookDto>> GetAllBooks() // Define a method to get all students.
        {
            //if (StudentDataSimulation.StudentsList.Count == 0) 
            //{
            //    return NotFound("No Students Found!");
            //}
            //return Ok(StudentDataSimulation.StudentsList); // Returns the list of students.
            List<BookDto> BookList = LibraryAPIBusinessLayer.BusinessLayer.Books.GetAllBooks();

            if (BookList.Count == 0)
            {
                return NotFound("No Books Found!");
            }
            return Ok(BookList); // Returns the list of students.

        }



        [HttpGet("{id}", Name = "GetBookById")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<BookDto> GetBooksById(int id)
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
            LibraryAPIBusinessLayer.BusinessLayer.Books Book = LibraryAPIBusinessLayer.BusinessLayer.Books.Find(id);

            if (Book == null)
            {
                return NotFound($"Book with ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            BookDto BDto = Book.BDto;

            //we return the DTO not the student object.
            return Ok(BDto);

        }
        [HttpPost(Name = "AddNewBooks")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<BookDto> AddCategories(BookDto bookdto)
        {
            //we validate the data here

            //if (newStudentDTO == null || string.IsNullOrEmpty(newStudentDTO.Name) || newStudentDTO.Age < 0 || newStudentDTO.Grade < 0)
            //{
            //    return BadRequest("Invalid student data.");
            //}
            //if (memberDto == null || string.IsNullOrEmpty(memberDto.FullName) || string.IsNullOrEmpty(memberDto.Phone) || string.IsNullOrEmpty(memberDto.Email) || string.IsNullOrEmpty(memberDto.PasswordHash) || string.IsNullOrEmpty(memberDto.Nationalid) || string.IsNullOrEmpty(memberDto.Address))
            //{
            //    return BadRequest("Invalid student data.");
            //}

            //if (bookdto == null ||
            //  string.IsNullOrEmpty(bookdto.Title) || string.IsNullOrEmpty(bookdto.ISBN) || string.IsNullOrEmpty(bookdto.PublicationYear) ||
            //  string.IsNullOrEmpty(bookdto.PasswordHash) || string.IsNullOrEmpty(bookdto.Address))
            //{
            //    return BadRequest("Invalid Publisher data.");


            //}
            if (bookdto == null ||
                       string.IsNullOrEmpty(bookdto.Title) ||
                       string.IsNullOrEmpty(bookdto.ISBN) ||
                       (bookdto.PublicationYear.HasValue && bookdto.PublicationYear <= 0) ||
                       (!string.IsNullOrEmpty(bookdto.Edition) && bookdto.Edition.Length > 50) ||
                       (!string.IsNullOrEmpty(bookdto.Language) && bookdto.Language.Length > 50) ||
                       (bookdto.Pages.HasValue && bookdto.Pages <= 0) ||
                       (!string.IsNullOrEmpty(bookdto.Description) && bookdto.Description.Length > 4000) ||
                       bookdto.CategoryId < 1 ||
                       bookdto.PublisherId < 1)
            {
                return BadRequest("Invalid Book data.");
            }

            //newStudent.Id = StudentDataSimulation.StudentsList.Count > 0 ? StudentDataSimulation.StudentsList.Max(s => s.Id) + 1 : 1;

            LibraryAPIBusinessLayer.BusinessLayer.Books books = new LibraryAPIBusinessLayer.BusinessLayer.Books(new BookDto(bookdto.Id, bookdto.Title ,bookdto.ISBN, bookdto.PublicationYear, bookdto.Edition, bookdto.Language , bookdto.Pages , bookdto.Description , bookdto.CategoryId , bookdto.PublisherId));
            books.Save();

            // books.Id = books.Id;
            bookdto.Id = books.Id;
            //we return the DTO only not the full student object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.

            //  return CreatedAtRoute("GetBookById", new { id = books.Id }, bookdto);
            return CreatedAtRoute("GetBookById", new { id = bookdto.Id }, bookdto);

        }

        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdateBooks")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<BookDto> UpdateBooks(int id, BookDto updatedBooks)
        {
            //if (id < 1 || updatedStudent == null || string.IsNullOrEmpty(updatedStudent.Name) || string.IsNullOrEmpty(updatedStudent.Email) || string.IsNullOrEmpty(updatedStudent.PasswordHash) || string.IsNullOrEmpty(updatedStudent.Role) || updatedStudent.Age < 0 || updatedStudent.Grade < 0)
            //{
            //    return BadRequest("Invalid student data.");
            //}
            //if (updatedPublishers == null ||
            //   string.IsNullOrEmpty(updatedPublishers.Name) || string.IsNullOrEmpty(updatedPublishers.Phone) || string.IsNullOrEmpty(updatedPublishers.Email) || string.IsNullOrEmpty(updatedPublishers.PasswordHash) ||
            //   string.IsNullOrEmpty(updatedPublishers.Address))
            //{
            //    return BadRequest("Invalid Publisher data.");
            //}
            if (updatedBooks == null ||
                      string.IsNullOrEmpty(updatedBooks.Title) ||
                      string.IsNullOrEmpty(updatedBooks.ISBN) ||
                      (updatedBooks.PublicationYear.HasValue && updatedBooks.PublicationYear <= 0) ||
                      (!string.IsNullOrEmpty(updatedBooks.Edition) && updatedBooks.Edition.Length > 50) ||
                      (!string.IsNullOrEmpty(updatedBooks.Language) && updatedBooks.Language.Length > 50) ||
                      (updatedBooks.Pages.HasValue && updatedBooks.Pages <= 0) ||
                      (!string.IsNullOrEmpty(updatedBooks.Description) && updatedBooks.Description.Length > 4000) ||
                      updatedBooks.CategoryId < 1 ||
                      updatedBooks.PublisherId < 1)
            {
                return BadRequest("Invalid Book data.");
            }
            //var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);

            LibraryAPIBusinessLayer.BusinessLayer.Books books = LibraryAPIBusinessLayer.BusinessLayer.Books.Find(id);


            if (books == null)
            {
                return NotFound($"Book with ID {id} not found.");
            }


            books.Title = updatedBooks.Title;
            books.ISBN = updatedBooks.ISBN;
            books.PublicationYear = updatedBooks.PublicationYear;
            books.Edition = updatedBooks.Edition;
            books.Language = updatedBooks.Language;
            books.Pages = updatedBooks.Pages;
            books.Description = updatedBooks.Description;
            books.CategoryId = updatedBooks.CategoryId;
            books.PublisherId = updatedBooks.PublisherId;


            books.Save();

            //we return the DTO not the full student object.
            return Ok(books.BDto);

        }

        [HttpDelete("{id}", Name = "DeleteBooks")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteBooks(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            // var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);
            // StudentDataSimulation.StudentsList.Remove(student);

            if (LibraryAPIBusinessLayer.BusinessLayer.Books.DeleteBooks(id))

                return Ok($"Book with ID {id} has been deleted.");
            else
                return NotFound($"Book with ID {id} not found. no rows deleted!");
        }


    }
}
