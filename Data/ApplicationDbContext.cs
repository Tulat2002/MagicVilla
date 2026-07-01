using MagicVilla.Models;
using Microsoft.EntityFrameworkCore;

namespace MagicVilla.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    public DbSet<Villa> Villas { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Villa>().HasData(
            new Villa
            {
                Id = 1,
                Name = "Pool View",
                Details = "This is a beautiful villa with a pool view.",
                Rate = 400.0,
                Occupancy = 4,
                Sqft = 500,
                ImageUrl = "",
                Amenity = "",
                CreatedDate = DateTime.Now
            },
            new Villa
            {
                Id = 2,
                Name = "Beach View",
                Details = "This is a beautiful villa with a beach view.",
                Rate = 600.0,
                Occupancy = 6,
                Sqft = 700,
                ImageUrl = "",
                Amenity = "",
                CreatedDate = DateTime.Now
            },
            new Villa
            {
                Id = 3,
                Name = "Luxury Mountain Chalet",
                Details = "Ẩn mình giữa rừng thông thơ mộng, khí hậu trong lành, thiết kế phong cách châu Âu ấm cúng.",
                Rate = 350.0,
                Occupancy = 4,
                Sqft = 450,
                ImageUrl = "https://placehold.co/600x400",
                Amenity = "Fireplace, Mountain View Balcony, Bathtub, Wine Cellar",
                CreatedDate = DateTime.Now
            },
            new Villa
            {
                Id = 4,
                Name = "Imperial Penthouse Suite",
                Details = "Căn biệt thự tầng thượng đẳng cấp bậc nhất với tầm nhìn 360 độ toàn cảnh thành phố và biển.",
                Rate = 950.0,
                Occupancy = 8,
                Sqft = 1200,
                ImageUrl = "https://placehold.co/600x400",
                Amenity = "Rooftop Pool, Private Elevator, Sauna, 24/7 Butler Service",
                CreatedDate = DateTime.Now
            },
            new Villa
            {
                Id = 5,
                Name = "Eco Forest Retreat",
                Details = "Dành cho những ai yêu thiên nhiên, không gian yên tĩnh tuyệt đối, sử dụng năng lượng xanh.",
                Rate = 250.0,
                Occupancy = 2,
                Sqft = 350,
                ImageUrl = "https://placehold.co/600x400",
                Amenity = "Organic Garden, Bicycle Free, Yoga Deck, Nature Trail",
                CreatedDate = DateTime.Now
            }
        );
    }
}
