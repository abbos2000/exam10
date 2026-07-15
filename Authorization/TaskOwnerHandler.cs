using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using exam10.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace exam10.Authorization
{
    public class TaskOwnerHandler  
    : AuthorizationHandler<TaskOwnerRequirement, int>
    {
        private readonly AppDbContext _context;

        public TaskOwnerHandler(AppDbContext context)
        {
            _context = context;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            TaskOwnerRequirement requirement,
            int taskId)
        {
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var isManager = context.User.IsInRole("Manager");

            if (isManager)
            {
                context.Succeed(requirement);
                return;
            }

            var task = await _context.Tasks
                .FirstOrDefaultAsync(x => x.Id == taskId);

            if (task == null)
                return;

            if (task.OwnerId == userId)
            {
                context.Succeed(requirement);
            }
        }
    }
}