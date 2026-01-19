using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    public class MembersController(AppDbContext context) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AppUser>>> GetMembers()
        {
            // var menbers = context.Users.ToList();
            var menbers =await  context.Users.ToListAsync();


            return menbers;
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<AppUser>> GetMember(string id)
        {
            // var member = context.Users.Find(id);
            var member =await context.Users.FindAsync(id);

            if(member==null)
                return NotFound();

            return member;
        }
    }
}
