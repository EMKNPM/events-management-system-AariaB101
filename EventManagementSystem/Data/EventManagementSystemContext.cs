using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EventManagementSystem.Models;

namespace EventManagementSystem.Data
{
    public class EventManagementSystemContext : DbContext
    {
        public EventManagementSystemContext (DbContextOptions<EventManagementSystemContext> options)
            : base(options)
        {
        }

        public DbSet<EventManagementSystem.Models.Event> Event { get; set; } = default!;
        public DbSet<EventManagementSystem.Models.Registration> Registration { get; set; } = default!;
    }
}
