using System;
using System.Web.Http;
using EmployeeManagementAPI.BusinessLogic;
using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.Controllers
{
    public class EmployeesController : ApiController
    {
        private readonly EmployeeBusinessLogic _businessLogic;

        public EmployeesController()
        {
            _businessLogic = new EmployeeBusinessLogic();
        }

        // GET: api/Employees
        [HttpGet]
        public IHttpActionResult Get()
        {
            try
            {
                return Ok(_businessLogic.GetEmployees());
            }
            catch (Exception)
            {
                return InternalServerError();
            }
        }

        // GET: api/Employees/id
        [HttpGet]
        public IHttpActionResult Get(int id)
        {
            try
            {
                Employee employee = _businessLogic.GetEmployeeByID(id);

                if (employee == null)
                    return NotFound();

                return Ok(employee);
            }
            catch (Exception)
            {
                return InternalServerError();
            }
        }

        // POST: api/Employees
        [HttpPost]
        public IHttpActionResult Post([FromBody] Employee employee)
        {
            if (employee == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                int newID = _businessLogic.InsertEmployee(employee);

                employee.ID = newID;

                return CreatedAtRoute(
                    "DefaultApi",
                    new { id = newID },
                    employee
                );
            }
            catch (Exception)
            {
                return InternalServerError();
            }
        }

        // PUT: api/Employees/id
        [HttpPut]
        public IHttpActionResult Put(int id, [FromBody] Employee employee)
        {
            if (employee == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                bool updated = _businessLogic.UpdateEmployee(id, employee);

                if (!updated)
                    return NotFound();

                return Ok("Employee updated successfully.");
            }
            catch (Exception)
            {
                return InternalServerError();
            }
        }

        // DELETE: api/Employees/id
        [HttpDelete]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                bool deleted = _businessLogic.DeleteEmployee(id);

                if (!deleted)
                    return NotFound();

                return Ok("Employee deleted successfully.");
            }
            catch (Exception)
            {
                return InternalServerError();
            }
        }
    }
}