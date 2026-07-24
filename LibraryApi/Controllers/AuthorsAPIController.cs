using LibraryAPIDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers
{
   // [Route("api/[controller]")]
    [Route("api/AuthorsAPI")]

    [ApiController]
    [Authorize(Roles = "Employee")]

    public class AuthorsAPIController : ControllerBase
    {

        [HttpGet("All", Name = "GetAllAuthors")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //here we used StudentDTO
        public ActionResult<IEnumerable<AuthorDto>> GetAllAuthors() // Define a method to get all students.
        {
            //if (StudentDataSimulation.StudentsList.Count == 0) 
            //{
            //    return NotFound("No Students Found!");
            //}
            //return Ok(StudentDataSimulation.StudentsList); // Returns the list of students.
            List<AuthorDto> AuthorList = LibraryAPIBusinessLayer.BusinessLayer.Authors.GetAllAuthors();

            if (AuthorList.Count == 0)
            {
                return NotFound("No Students Found!");
            }
            return Ok(AuthorList); // Returns the list of students.

        }



        [HttpGet("{id}", Name = "GetAuthorById")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<AuthorDto> GetAuthorById(int id)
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
            LibraryAPIBusinessLayer.BusinessLayer.Authors Author = LibraryAPIBusinessLayer.BusinessLayer.Authors.Find(id);

            if (Author == null)
            {
                return NotFound($"Author with ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            AuthorDto ADto = Author.ADto;

            //we return the DTO not the student object.
            return Ok(ADto);

        }

        [HttpPost(Name = "AddNewAuthor")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<AuthorDto> AddCategories(AuthorDto authordto)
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

            if (authordto == null ||
              string.IsNullOrEmpty(authordto.FullName) || authordto.BirthDate == DateTime.MinValue ||

              string.IsNullOrEmpty(authordto.Country) || string.IsNullOrEmpty(authordto.Biography))
            {
                return BadRequest("Invalid Author data.");
            }
            //newStudent.Id = StudentDataSimulation.StudentsList.Count > 0 ? StudentDataSimulation.StudentsList.Max(s => s.Id) + 1 : 1;

            LibraryAPIBusinessLayer.BusinessLayer.Authors Authors = new LibraryAPIBusinessLayer.BusinessLayer.Authors(new AuthorDto(authordto.Id, authordto.FullName, authordto.BirthDate , authordto.Country , authordto.Biography));
            Authors.Save();

            Authors.Id = Authors.Id;

            //we return the DTO only not the full student object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.

            return CreatedAtRoute("GetAuthorById", new { id = authordto.Id }, authordto);


        }
        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdateAuther")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<AuthorDto> UpdateAuthor(int id, AuthorDto updatedauthor)
        {
            //if (id < 1 || updatedStudent == null || string.IsNullOrEmpty(updatedStudent.Name) || string.IsNullOrEmpty(updatedStudent.Email) || string.IsNullOrEmpty(updatedStudent.PasswordHash) || string.IsNullOrEmpty(updatedStudent.Role) || updatedStudent.Age < 0 || updatedStudent.Grade < 0)
            //{
            //    return BadRequest("Invalid student data.");
            //}
            if (updatedauthor == null ||
               string.IsNullOrEmpty(updatedauthor.FullName) || updatedauthor.BirthDate == DateTime.MinValue || string.IsNullOrEmpty(updatedauthor.Country)||
               string.IsNullOrEmpty(updatedauthor.Biography))
            {
                return BadRequest("Invalid Author data.");
            }
            //var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);

            LibraryAPIBusinessLayer.BusinessLayer.Authors Author = LibraryAPIBusinessLayer.BusinessLayer.Authors.Find(id);


            if (Author == null)
            {
                return NotFound($"Author with ID {id} not found.");
            }


            Author.FullName = updatedauthor.FullName;
            Author.BirthDate = updatedauthor.BirthDate;
            Author.Country = updatedauthor.Country;
            Author.Biography = updatedauthor.Biography;

            Author.Save();

            //we return the DTO not the full student object.
            return Ok(Author.ADto);

        }

        [HttpDelete("{id}", Name = "DeleteAuthors")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteAuthors(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            // var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);
            // StudentDataSimulation.StudentsList.Remove(student);

            if (LibraryAPIBusinessLayer.BusinessLayer.Authors.DeleteAuthors(id))

                return Ok($"Author with ID {id} has been deleted.");
            else
                return NotFound($"Author with ID {id} not found. no rows deleted!");
        }
    }
}
