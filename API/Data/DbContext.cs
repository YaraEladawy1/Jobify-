using System;
using Api.Entites;
using Microsoft.EntityFrameworkCore;
namespace API.Data;
public class DBcontext(DbContextOptions options) : DbContext(options)
{
    public DbSet<AppUser> Users { get; set; }
}