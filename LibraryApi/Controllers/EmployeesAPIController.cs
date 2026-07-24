using LibraryAPIDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/EmployeesAPI")]

    [ApiController]
    public class EmployeesAPIController : ControllerBase
    {
        [Authorize(Roles = "Employee")]

        [HttpGet("All", Name = "GetAllEmployees")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //here we used StudentDTO
        public ActionResult<IEnumerable<EmployeeDto>> GetAllEmployees() // Define a method to get all students.
        {
            //if (StudentDataSimulation.StudentsList.Count == 0) 
            //{
            //    return NotFound("No Students Found!");
            //}
            //return Ok(StudentDataSimulation.StudentsList); // Returns the list of students.
            List<EmployeeDto> EmployeeList = LibraryAPIBusinessLayer.BusinessLayer.Employees.GetAllEmployees();

            if (EmployeeList.Count == 0)
            {
                return NotFound("No Students Found!");
            }
            return Ok(EmployeeList); // Returns the list of students.

        }
        [Authorize(Roles = "Employee")]

        [HttpGet("{id}", Name = "GetEmployeeById")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<EmployeeDto> GetEmployeeById(int id)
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
            LibraryAPIBusinessLayer.BusinessLayer.Employees Employee = LibraryAPIBusinessLayer.BusinessLayer.Employees.Find(id);

            if (Employee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            //here we get only the DTO object to send it back.
            EmployeeDto EDto = Employee.EDto;

            //we return the DTO not the student object.
            return Ok(EDto);

        }





        [Authorize(Roles = "Employee")]

        [HttpPost(Name = "AddEmployees")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<EmployeeDto> AddEmployees(EmployeeDto employeedto)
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
            if (employeedto == null ||
               string.IsNullOrEmpty(employeedto.FullName) ||
               string.IsNullOrEmpty(employeedto.Phone) ||
               string.IsNullOrEmpty(employeedto.Email) ||
               string.IsNullOrEmpty(employeedto.PasswordHash) ||
               string.IsNullOrEmpty(employeedto.JobTitle) ||
               employeedto.HireDate == DateTime.MinValue )
            {
                return BadRequest("Invalid Employee data.");
            }

            //newStudent.Id = StudentDataSimulation.StudentsList.Count > 0 ? StudentDataSimulation.StudentsList.Max(s => s.Id) + 1 : 1;

            LibraryAPIBusinessLayer.BusinessLayer.Employees employees = new LibraryAPIBusinessLayer.BusinessLayer.Employees(new EmployeeDto(employeedto.Id, employeedto.FullName, employeedto.Phone, employeedto.Email, employeedto.PasswordHash, employeedto.JobTitle , employeedto.HireDate, employeedto.IsActive));
            employees.Save();

            //employeedto.Id = employeedto.Id;
            employeedto.Id = employees.Id;
            //we return the DTO only not the full student object
            //we dont return Ok here,we return createdAtRoute: this will be status code 201 created.

            return CreatedAtRoute("GetEmployeeById", new { id = employeedto.Id }, employeedto);

        }


        [Authorize(Roles = "Employee")]

        //here we use http put method for update
        [HttpPut("{id}", Name = "UpdateEmployee")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<EmployeeDto> UpdateEmployee(int id, EmployeeDto updatedEmployee)
        {
            //if (id < 1 || updatedStudent == null || string.IsNullOrEmpty(updatedStudent.Name) || string.IsNullOrEmpty(updatedStudent.Email) || string.IsNullOrEmpty(updatedStudent.PasswordHash) || string.IsNullOrEmpty(updatedStudent.Role) || updatedStudent.Age < 0 || updatedStudent.Grade < 0)
            //{
            //    return BadRequest("Invalid student data.");
            //}
            if (updatedEmployee == null ||
               string.IsNullOrEmpty(updatedEmployee.FullName) ||
               string.IsNullOrEmpty(updatedEmployee.Phone) ||
               string.IsNullOrEmpty(updatedEmployee.Email) ||
               string.IsNullOrEmpty(updatedEmployee.PasswordHash) ||
               string.IsNullOrEmpty(updatedEmployee.JobTitle) ||
             
               updatedEmployee.HireDate == DateTime.MinValue)
            {
                return BadRequest("Invalid Employee data.");
            }
            //var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);

            LibraryAPIBusinessLayer.BusinessLayer.Employees Emoloyee = LibraryAPIBusinessLayer.BusinessLayer.Employees.Find(id);


            if (Emoloyee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }


            Emoloyee.FullName = updatedEmployee.FullName;
            Emoloyee.Phone = updatedEmployee.Phone;
            Emoloyee.Email = updatedEmployee.Email;
            Emoloyee.PasswordHash = updatedEmployee.PasswordHash;
            Emoloyee.JobTitle = updatedEmployee.JobTitle;
            Emoloyee.HireDate = updatedEmployee.HireDate;
            Emoloyee.IsActive = updatedEmployee.IsActive;
            Emoloyee.Save();

            //we return the DTO not the full student object.
            return Ok(Emoloyee.EDto);

        }
        [Authorize(Roles = "Employee")]

        [HttpDelete("{id}", Name = "DeleteEmployees")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteEmployee(int id)
        {
            if (id < 1)
            {
                return BadRequest($"Not accepted ID {id}");
            }

            // var student = StudentDataSimulation.StudentsList.FirstOrDefault(s => s.Id == id);
            // StudentDataSimulation.StudentsList.Remove(student);

            if (LibraryAPIBusinessLayer.BusinessLayer.Employees.DeleteEmployee(id))

                return Ok($"Employee with ID {id} has been deleted.");
            else
                return NotFound($"Employee with ID {id} not found. no rows deleted!");
        }
    }
}
