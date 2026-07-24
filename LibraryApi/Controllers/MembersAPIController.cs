//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using LibraryAPIBusinessLayer;
using LibraryAPIDataAccessLayer;
//using StudentApi.Models;
//using StudentApi.DataSimulation;
using System.Collections.Generic;
using System.Data;
using System.Security.Claims;


namespace LibraryApi.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/MembersAPI")]
    [ApiController]

    public class MembersAPIController : ControllerBase
    {
        [Authorize(Roles = "Employee")]

        [HttpGet("All", Name = "GetAllMembers")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //here we used StudentDTO
        public ActionResult<IEnumerable<MemberDto>> GetAllMembers() // Define a method to get all students.
        {
            //if (StudentDataSimulation.StudentsList.Count == 0) 
            //{
            //    return NotFound("No Students Found!");
            //}
            //return Ok(StudentDataSimulation.StudentsList); // Returns the list of students.
            List<MemberDto> MembersList = LibraryAPIBusinessLayer.BusinessLayer.Members.GetAllMembers();

            if (MembersList.Count == 0)
            {
                return NotFound("No Members Found!");
            }
            return Ok(MembersList); // Returns the list of students.

        }

        [Authorize(Roles = "Employee")]

        [HttpGet("{id}", Name = "GetMemberById")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<MemberDto> GetMemberById(int id)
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
               LibraryAPIBusinessLayer.BusinessLayer.Members Member = LibraryAPIBusinessLayer.BusinessLayer.Members.Find(id);

            if (Member == null)
            {
                return NotFound($"Member with ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            MemberDto MDto = Member.MDto;

            //we return the DTO not the student object.
            return Ok(MDto);

        }


        [Authorize(Roles = "Employee")]

        [HttpPost(Name = "AddMembers")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<MemberDto> AddMembers(MemberDto memberDto)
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
            if (memberDto == null ||
               string.IsNullOrEmpty(memberDto.FullName) ||
               string.IsNullOrEmpty(memberDto.Phone) ||
               string.IsNullOrEmpty(memberDto.Email) ||
               string.IsNullOrEmpty(memberDto.PasswordHash) ||
               string.IsNullOrEmpty(memberDto.Nationalid) ||
               string.IsNullOrEmpty(memberDto.Address) ||
               memberDto.DateOfBirth == DateTime.MinValue ||
               memberDto.MembershipDate == DateTime.MinValue)
            {
                return BadRequest("Invalid member data.");
            }

            //newStudent.Id = StudentDataSimulation.StudentsList.Count > 0 ? StudentDataSimulation.StudentsList.Max(s => s.Id) + 1 : 1;

            LibraryAPIBusinessLayer.BusinessLayer.Members Members = new LibraryAPIBusinessLayer.BusinessLayer.Members(new MemberDto(memberDto.Id, memberDto.FullName, memberDto.Phone, memberDto.Email, memberDto.PasswordHash, memberDto.Nationalid, memberDto.Address , memberDto.DateOfBirth , memberDto.MembershipDate , memberDto.IsActive));
            Members.Save();

            memberDto.Id = Members.Id;

            //we return the DTO only not the full student object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.

            return CreatedAtRoute("GetMemberById", new { id = memberDto.Id }, memberDto);

        }
        [Authorize(Roles = "Employee")]

        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdateMember")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<MemberDto> UpdateStudent(int id, MemberDto updatedMember)
        {
            //if (id < 1 || updatedStudent == null || string.IsNullOrEmpty(updatedStudent.Name) || string.IsNullOrEmpty(updatedStudent.Email) || string.IsNullOrEmpty(updatedStudent.PasswordHash) || string.IsNullOrEmpty(updatedStudent.Role) || updatedStudent.Age < 0 || updatedStudent.Grade < 0)
            //{
            //    return BadRequest("Invalid student data.");
            //}
            if (updatedMember == null ||
               string.IsNullOrEmpty(updatedMember.FullName) ||
               string.IsNullOrEmpty(updatedMember.Phone) ||
               string.IsNullOrEmpty(updatedMember.Email) ||
               string.IsNullOrEmpty(updatedMember.PasswordHash) ||
               string.IsNullOrEmpty(updatedMember.Nationalid) ||
               string.IsNullOrEmpty(updatedMember.Address) ||
               updatedMember.DateOfBirth == DateTime.MinValue ||
               updatedMember.MembershipDate == DateTime.MinValue)
            {
                return BadRequest("Invalid member data.");
            }
            //var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);

            LibraryAPIBusinessLayer.BusinessLayer.Members Member = LibraryAPIBusinessLayer.BusinessLayer.Members.Find(id);


            if (Member == null)
            {
                return NotFound($"Member with ID {id} not found.");
            }


            Member.FullName = updatedMember.FullName;
            Member.Phone = updatedMember.Phone;
            Member.Email = updatedMember.Email;
            Member.PasswordHash = updatedMember.PasswordHash;
            Member.Nationalid = updatedMember.Nationalid;
            Member.Address = updatedMember.Address;
            Member.DateOfBirth = updatedMember.DateOfBirth;
            Member.MembershipDate = updatedMember.MembershipDate;
            Member.IsActive = updatedMember.IsActive;
            Member.Save();

            //we return the DTO not the full student object.
            return Ok(Member.MDto);

        }
        [Authorize(Roles = "Employee")]

        [HttpDelete("{id}", Name = "DeleteMember")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteStudent(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            // var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);
            // StudentDataSimulation.StudentsList.Remove(student);

            if (LibraryAPIBusinessLayer.BusinessLayer.Members.DeleteStudent(id))

                return Ok($"Member with ID {id} has been deleted.");
            else
                return NotFound($"Member with ID {id} not found. no rows deleted!");
        }


    }
}
