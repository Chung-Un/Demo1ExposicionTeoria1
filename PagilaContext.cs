using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PagilaOperaciones
{
    //clases de entidad
    [Table("film")]
    public class Film
    {
        [Key]
        [Column("film_id")]
        public int FilmId { get; set; }
        
        [Column("title")]
        public string Title { get; set; }
        
        [Column("description")]
        public string Description { get; set; }
        
        [Column("release_year")]
        public int? ReleaseYear { get; set; }
        
        [Column("length")]
        public short? Length { get; set; }
        
        [Column("rating")]
        public string Rating { get; set; }
    }

    [Table("customer")]
    public class Customer
    {
        [Key]
        [Column("customer_id")]
        public int CustomerId { get; set; }
        
        [Column("first_name")]
        public string FirstName { get; set; }
        
        [Column("last_name")]
        public string LastName { get; set; }
        
        [Column("email")]
        public string Email { get; set; }
        
        [Column("activebool")]
        public bool Activebool { get; set; }
    }

    [Table("city")]
    public class City
    {
        [Key]
        [Column("city_id")]
        public int CityId { get; set; }
        
        [Column("city")]
        public string CityName { get; set; }
        
        [Column("country_id")]
        public int CountryId { get; set; }
        
        [ForeignKey("CountryId")]
        public Country Country { get; set; }
    }

    [Table("country")]
    public class Country
    {
        [Key]
        [Column("country_id")]
        public int CountryId { get; set; }
        
        [Column("country")]
        public string CountryName { get; set; }
    }
    
    [Table("rental")]
    public class Rental
    {
        [Key]
        [Column("rental_id")]
        public int RentalId {get; set;}
        [Column("rental_date")]
        public DateTime RentalDate { get; set; }
        
        [Column("inventory_id")]
        public int InventoryId { get; set; }
        
        [Column("customer_id")]
        public int CustomerId { get; set; }
        
        [Column("return_date")]
        public DateTime? ReturnDate { get; set; }  
        
        [Column("staff_id")]
        public int StaffId { get; set; }
        
        [Column("last_update")]
        public DateTime LastUpdate { get; set; }
    }

    //dbcontext
    public class PagilaContext : DbContext
    {
        public DbSet<Film> Films { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Rental> Rentals {get; set;}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Database=pagila;Username=postgres;Password=1234");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //conversion para rating
            modelBuilder.Entity<Film>()
                .Property(f => f.Rating)
                .HasConversion<string>();
                
            //realcion City-Country
            modelBuilder.Entity<City>()
                .HasOne(c => c.Country)
                .WithMany()
                .HasForeignKey(c => c.CountryId);
        }
    }
}