using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using InsurancePOC.API.Models;

namespace InsurancePOC.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // ✅ Requires login
    public class PolicyController : ControllerBase
    {
        private static List<Policy> policies = new List<Policy>
        {
            new Policy { Id = 1, PolicyName = "Health Plus", PolicyType = "Health", CustomerId = 1 },
            new Policy { Id = 2, PolicyName = "Auto Secure", PolicyType = "Auto", CustomerId = 2 }
        };

        // ✅ GET ALL
        [HttpGet]
        public IActionResult GetPolicies()
        {
            return Ok(policies);
        }

        // ✅ ADD
        [HttpPost]
        public IActionResult AddPolicy(Policy policy)
        {
            policy.Id = policies.Count + 1;
            policies.Add(policy);
            return Ok(policy);
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public IActionResult UpdatePolicy(int id, Policy updated)
        {
            var p = policies.FirstOrDefault(x => x.Id == id);
            if (p == null) return NotFound();

            p.PolicyName = updated.PolicyName;
            p.PolicyType = updated.PolicyType;
            p.CustomerId = updated.CustomerId;

            return Ok(p);
        }

        // ✅ DELETE (ADMIN ONLY)
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public IActionResult DeletePolicy(int id)
        {
            var p = policies.FirstOrDefault(x => x.Id == id);
            if (p == null) return NotFound();

            policies.Remove(p);
            return Ok();
        }
    }
}