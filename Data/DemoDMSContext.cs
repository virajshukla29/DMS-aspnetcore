using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DemoDMS.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DemoDMS.Data
{
    public class DemoDMSContext : IdentityDbContext<IdentityUser>
    {
        public DemoDMSContext(DbContextOptions<DemoDMSContext> options) : base(options) {}

        public DbSet<DemoDMS.Models.Folder> Folder { get; set; }

        public DbSet<DemoDMS.Models.Document> Document { get; set; }
    }
}
