using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using InsurancePOC.API.Models;

namespace InsurancePOC.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // ✅ Requires login
    public class CustomerController : ControllerBase
    {
        private static List<Customer> customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Aditi", Email = "aditi@test.com" },
            new Customer { Id = 2, Name = "John", Email = "john@test.com" }
        };

        // ✅ GET ALL
        [HttpGet]
        public IActionResult GetCustomers()
        {
            return Ok(customers);
        }

        // ✅ ADD
        [HttpPost]
        public IActionResult AddCustomer(Customer customer)
        {
            customer.Id = customers.Count + 1;
            customers.Add(customer);
            return Ok(customer);
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public IActionResult UpdateCustomer(int id, Customer updated)
        {
            var c = customers.FirstOrDefault(x => x.Id == id);
            if (c == null) return NotFound();

            c.Name = updated.Name;
            c.Email = updated.Email;

            return Ok(c);
        }

        // ✅ DELETE (ADMIN ONLY)
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult DeleteCustomer(int id)
        {
            var c = customers.FirstOrDefault(x => x.Id == id);
            if (c == null) return NotFound();

            customers.Remove(c);
            return Ok();
        }
    }
}
