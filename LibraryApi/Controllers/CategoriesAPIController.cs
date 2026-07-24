using LibraryAPIDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers
{
   // [Route("api/[controller]")]
    [Route("api/CategoriesAPI")]

    [ApiController]
    [Authorize(Roles = "Employee")]
    public class CategoriesAPIController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllCategories")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //here we used StudentDTO
        public ActionResult<IEnumerable<CategoryDTO>> GetAllCategories() // Define a method to get all students.
        {
            //if (StudentDataSimulation.StudentsList.Count == 0) 
            //{
            //    return NotFound("No Students Found!");
            //}
            //return Ok(StudentDataSimulation.StudentsList); // Returns the list of students.
            List<CategoryDTO> CategoryList = LibraryAPIBusinessLayer.BusinessLayer.Categories.GetAllCategories();

            if (CategoryList.Count == 0)
            {
                return NotFound("No Categories Found!");
            }
            return Ok(CategoryList); // Returns the list of students.

        }


        [HttpGet("{id}", Name = "GetCategoryById")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<CategoryDTO> GetCategoryById(int id)
        {

            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            
            LibraryAPIBusinessLayer.BusinessLayer.Categories Category = LibraryAPIBusinessLayer.BusinessLayer.Categories.Find(id);

            if (Category == null)
            {
                return NotFound($"Category with ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            CategoryDTO CDto = Category.CDto;

            //we return the DTO not the student object.
            return Ok(CDto);

        }


        [HttpPost(Name = "AddCategories")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<CategoryDTO> AddCategories(CategoryDTO categorydto)
        {
            

            if (categorydto == null ||
              string.IsNullOrEmpty(categorydto.CategoryName) ||
              string.IsNullOrEmpty(categorydto.Description))
            {
                return BadRequest("Invalid Category data.");
            }

            LibraryAPIBusinessLayer.BusinessLayer.Categories Categories = new LibraryAPIBusinessLayer.BusinessLayer.Categories(new CategoryDTO(categorydto.CategoryID, categorydto.CategoryName , categorydto.Description));
            Categories.Save();

            //categorydto.CategoryID = categorydto.CategoryID;
            categorydto.CategoryID = Categories.Id;
            

            return CreatedAtRoute("GetCategoryById", new { id = categorydto.CategoryID }, categorydto);


        }

        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdateCategories")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<CategoryDTO> UpdateCategory(int id, CategoryDTO updatedCategory)
        {
            
            if (updatedCategory == null ||
               string.IsNullOrEmpty(updatedCategory.CategoryName) ||
               string.IsNullOrEmpty(updatedCategory.Description) )
            {
                return BadRequest("Invalid Category data.");
            }

            LibraryAPIBusinessLayer.BusinessLayer.Categories Category = LibraryAPIBusinessLayer.BusinessLayer.Categories.Find(id);


            if (Category == null)
            {
                return NotFound($"Category with ID {id} not found.");
            }


            Category.CategoryName = updatedCategory.CategoryName;
            Category.Description = updatedCategory.Description;

            Category.Save();

            //we return the DTO not the full student object.
            return Ok(Category.CDto);

        }
        [HttpDelete("{id}", Name = "DeleteCategories")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteCategories(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            

            if (LibraryAPIBusinessLayer.BusinessLayer.Categories.DeleteCategory(id))

                return Ok($"Category with ID {id} has been deleted.");
            else
                return NotFound($"Category with ID {id} not found. no rows deleted!");
        }
    }
}
