using LibraryAPIDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static LibraryAPIBusinessLayer.BusinessLayer;

namespace LibraryApi.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/PublishersAPI")]

    [ApiController]
    [Authorize(Roles = "Employee")]
    public class PublishersAPIController : ControllerBase
    {


        [HttpGet("All", Name = "GetAllPublishers")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //here we used StudentDTO
        public ActionResult<IEnumerable<PublisherDto>> GetAllAuthors() // Define a method to get all students.
        {
            
            List<PublisherDto> PublisherList = LibraryAPIBusinessLayer.BusinessLayer.Publishers.GetAllPublishers();

            if (PublisherList.Count == 0)
            {
                return NotFound("No Publishers Found!");
            }
            return Ok(PublisherList); // Returns the list of students.

        }



        [HttpGet("{id}", Name = "GetPublisherById")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<PublisherDto> GetPublisherById(int id)
        {

            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            
            LibraryAPIBusinessLayer.BusinessLayer.Publishers Publisher = LibraryAPIBusinessLayer.BusinessLayer.Publishers.Find(id);

            if (Publisher == null)
            {
                return NotFound($"Publisher with ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            PublisherDto PDto = Publisher.PDto;

            //we return the DTO not the student object.
            return Ok(PDto);

        }

        [HttpPost(Name = "AddNewPublishers")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<PublisherDto> AddCategories(PublisherDto publisherdto)
        {
            

            if (publisherdto == null ||
              string.IsNullOrEmpty(publisherdto.Name) ||  string.IsNullOrEmpty(publisherdto.Phone) || string.IsNullOrEmpty(publisherdto.Email)||
              string.IsNullOrEmpty(publisherdto.Address ))
            {
                return BadRequest("Invalid Publisher data.");
            }

            LibraryAPIBusinessLayer.BusinessLayer.Publishers publishers = new LibraryAPIBusinessLayer.BusinessLayer.Publishers(new PublisherDto(publisherdto.Id, publisherdto.Name, publisherdto.Phone, publisherdto.Email, publisherdto.Address));
            publishers.Save();

           // publishers.Id = publishers.Id;
            publisherdto.Id = publishers.Id;

            return CreatedAtRoute("GetPublisherById", new { id = publishers.Id }, publisherdto);


        }
        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdatePublishers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<PublisherDto> UpdatePublishers(int id, PublisherDto updatedPublishers)
        {
            
            if (updatedPublishers == null ||
               string.IsNullOrEmpty(updatedPublishers.Name) || string.IsNullOrEmpty(updatedPublishers.Phone) || string.IsNullOrEmpty(updatedPublishers.Email) ||
               string.IsNullOrEmpty(updatedPublishers.Address))
            {
                return BadRequest("Invalid Publisher data.");
            }

            LibraryAPIBusinessLayer.BusinessLayer.Publishers Publishers = LibraryAPIBusinessLayer.BusinessLayer.Publishers.Find(id);


            if (Publishers == null)
            {
                return NotFound($"Publisher with ID {id} not found.");
            }


            Publishers.Name = updatedPublishers.Name;
            Publishers.Phone = updatedPublishers.Phone;
            Publishers.Email = updatedPublishers.Email;
            Publishers.Address = updatedPublishers.Address;

            Publishers.Save();

            //we return the DTO not the full student object.
            return Ok(Publishers.PDto);

        }

        [HttpDelete("{id}", Name = "DeletePublishers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeletePublishers(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

           

            if (LibraryAPIBusinessLayer.BusinessLayer.Publishers.DeletePublishers(id))

                return Ok($"Publisher with ID {id} has been deleted.");
            else
                return NotFound($"Publisher with ID {id} not found. no rows deleted!");
        }




    }
}
