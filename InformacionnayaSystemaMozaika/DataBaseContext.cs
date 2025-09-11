using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
#nullable disable
namespace Предприятие_Мозайка
{
    public class DataBaseContext : DbContext
    {
        public DbSet<MaterialOnStorage> MaterialOnStorage { get; set; }
        public DbSet<Storage> Storage { get; set; }
        public DbSet<EmployeeMoveHistory> EmployeeMoveHistory { get; set; }
        public DbSet<Applications> Applications { get; set; }
        public DbSet<AccessLevel> AccessLevel { get; set; }
        public DbSet<EmployeeAccessLevel> EmployeeAccessLevel { get; set; }
        public DbSet<Employee> Employee { get; set; }
        public DbSet<Workshop> Workshop { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<ProductMaterials> ProductMaterials { get; set; }
        public DbSet<Dealer> Dealer { get; set; }
        public DbSet<SellLocations> SellLocations { get; set; }
        public DbSet<SellHistory> SellHistory { get; set; }
        public DbSet<RatingHistory> RatingHistory { get; set; }
        public DbSet<Package> Package { get; set; }
        public DbSet<Partner> Partner { get; set; }
        public DbSet<Material> Material { get; set; }
        public DbSet<SupplyHistory> SupplyHistory { get; set; }
        public DataBaseContext()
        {
            //Database.EnsureCreated();
        }
        public DataBaseContext(DbContextOptions<DataBaseContext> options)
            : base(options)
        {
            Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=DMitrii-PC;Initial Catalog=ИнформационнаяСистемаМозайка;Integrated Security=True;Encrypt=False");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            ConfigureRelationships(modelBuilder);
        }
        private void ConfigureRelationships(ModelBuilder modelBuilder)
        {
            // MaterialOnStorage -> Material
            modelBuilder.Entity<MaterialOnStorage>()
                .HasOne<Material>()
                .WithMany()
                .HasForeignKey(gt => gt.MaterialID)
                .OnDelete(DeleteBehavior.Restrict);
            // MaterialOnStorage -> StorageId
            modelBuilder.Entity<MaterialOnStorage>()
                .HasOne<Storage>()
                .WithMany()
                .HasForeignKey(gt => gt.StorageId)
                .OnDelete(DeleteBehavior.Restrict);
            // EmployeeMoveHistory -> EmployeeAccessLevel
            modelBuilder.Entity<EmployeeMoveHistory>()
                .HasOne<EmployeeAccessLevel>()
                .WithMany()
                .HasForeignKey(gt => gt.EmployeeAccessLevelId)
                .OnDelete(DeleteBehavior.Restrict);
            // Applications -> Partner
            modelBuilder.Entity<Applications>()
                .HasOne<Partner>()
                .WithMany()
                .HasForeignKey(gt => gt.PartnerId)
                .OnDelete(DeleteBehavior.Restrict);
            // Applications -> Product
            modelBuilder.Entity<Applications>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(gt => gt.ProductArticle)
                .OnDelete(DeleteBehavior.Restrict);
            //Applications -> Employee
            modelBuilder.Entity<Applications>()
                .HasOne<Employee>()
                .WithMany()
                .HasForeignKey(gt => gt.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
            // EmployeeAccessLevel -> AccessLevel
            modelBuilder.Entity<EmployeeAccessLevel>()
                .HasOne<AccessLevel>()
                .WithMany()
                .HasForeignKey(gt => gt.LevelId)
                .OnDelete(DeleteBehavior.Restrict);
            // EmployeeAccessLevel -> Employee
            modelBuilder.Entity<EmployeeAccessLevel>()
                .HasOne<Employee>()
                .WithMany()
                .HasForeignKey(gt => gt.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
            // Employee -> Workshop
            modelBuilder.Entity<Employee>()
                .HasOne<Workshop>()
                .WithMany()
                .HasForeignKey(gt => gt.WorkshopId)
                .OnDelete(DeleteBehavior.Restrict);
            // Workshop -> Product
            modelBuilder.Entity<Workshop>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(gt => gt.ProductArticle)
                .OnDelete(DeleteBehavior.Restrict);
            // SellLocations -> Partner
            modelBuilder.Entity<SellLocations>()
                .HasOne<Partner>()
                .WithMany()
                .HasForeignKey(gt => gt.PartnerId)
                .OnDelete(DeleteBehavior.Restrict);
            // SellHistory -> Partner
            modelBuilder.Entity<SellHistory>()
                .HasOne<Partner>()
                .WithMany()
                .HasForeignKey(gt => gt.PartnerID)
                .OnDelete(DeleteBehavior.Restrict);
            // SellHistory -> Product
            modelBuilder.Entity<SellHistory>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(gt => gt.ProductArticle)
                .OnDelete(DeleteBehavior.Restrict);
            // RatingHistory -> Partner
            modelBuilder.Entity<RatingHistory>()
                .HasOne<Partner>()
                .WithMany()
                .HasForeignKey(gt => gt.PartnerID)
                .OnDelete(DeleteBehavior.Restrict);
            // SupplyHistory -> MaterialOnStorage
            modelBuilder.Entity<SupplyHistory>()
                .HasOne<MaterialOnStorage>()
                .WithMany()
                .HasForeignKey(gt => gt.MaterialOnStorageID)
                .OnDelete(DeleteBehavior.Restrict);
            // SupplyHistory -> MaterialOnStorage
            modelBuilder.Entity<SupplyHistory>()
                .HasOne<Dealer>()
                .WithMany()
                .HasForeignKey(gt => gt.DealerID)
                .OnDelete(DeleteBehavior.Restrict);
            // ProductMaterials -> Material
            modelBuilder.Entity<ProductMaterials>()
                .HasOne<Material>()
                .WithMany()
                .HasForeignKey(gt => gt.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);
            // ProductMaterials -> Product
            modelBuilder.Entity<ProductMaterials>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(gt => gt.ProductArticle)
                .OnDelete(DeleteBehavior.Restrict);
            // Product -> Package
            modelBuilder.Entity<Product>()
                .HasOne<Package>()
                .WithMany()
                .HasForeignKey(gt => gt.PackageId)
                .OnDelete(DeleteBehavior.Restrict);
            // Составные ключи
            modelBuilder.Entity<ProductMaterials>()
                .HasKey(gt => new { gt.MaterialId, gt.ProductArticle });
        }
    }
    public class MaterialOnStorage
    {
        [Key]
        public int MaterialOnStorageID { get; set; }
        public int MaterialID { get; set; }
        public int StorageId { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal ReservedAmount { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalOnStorage { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal FreeLeft { get; set; }
    }
    public class Storage
    {
        public int StorageID { get; set; }
        public string address { get; set; }
    }
    public class EmployeeMoveHistory
    {
        [Key]
        public int EmployeeMoveHistoryId { get; set; }
        public int EmployeeAccessLevelId { get; set; }
        public DateTime date { get; set; }
        public int MoveType { get; set; }
    }
    public class Applications
    {
        [Key]
        public int ApplicationsID { get; set; }
        public int PartnerId { get; set; }
        public DateTime Date { get; set; }
        public int ProductArticle { get; set; }
        public int ProductAmount { get; set; }
        public DateTime DeliveryDate { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Cost { get; set; }
        public int ManagerId { get; set; }
        public int Status { get; set; }
    }
    public class AccessLevel
    {
        [Key]
        public int LevelId { get; set; }
        public string Door { get; set; }
    }
    public class EmployeeAccessLevel
    {
        [Key]
        public int EmployeeAccessLevelId { get; set; }
        public int LevelId { get; set; }
        public int EmployeeId { get; set; }
    }
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public DateOnly Bday { get; set; }
        public string? PassportData { get; set; } = null;
        public string? BankRequisites { get; set; } = null;
        public bool HasFamily { get; set; }
        public string HealthStatus { get; set; }
        public int? WorkshopId { get; set; } = null;
        public string Login { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
    }
    public class Workshop
    {
        [Key]
        public int WorkshopId { get; set; }
        public string address { get; set; }
        public int ProductArticle { get; set; }
    }
    public class Product
    {
        [Key]
        public int ProductArticle { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; } = null;
        public byte[]? Image { get; set; } = null;
        public int PackageId { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal MinimalPriceForPartner { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal WeightWithoutPackage { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal WeightWithPackage { get; set; }
        public byte[]? QualitySertificate { get; set; } = null;
        public string? QualityStandards { get; set; } = null;
        public TimeOnly TimeToCreate { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal PrimeCost { get; set; }
    }
    public class ProductMaterials
    {
        public int MaterialId { get; set; }
        public int ProductArticle { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal MaterialAmount { get; set; }
    }
    public class Dealer
    {
        [Key]
        public int DealerId { get; set; }
        public string INN { get; set; } 
        public string Type { get; set; }
        public string Name { get; set; }
    }
    public class SellLocations
    {
        [Key]
        public int LocationID { get; set; }
        public int PartnerId { get; set; }
        public string LegalAddress { get; set; }
    }
    public class SellHistory
    {
        [Key]
        public int SellID { get; set; }
        public int PartnerID { get; set; }
        public int ProductArticle { get; set; }
        public int Amount { get; set; }
        public DateOnly Date { get; set; }
    }
    public class RatingHistory
    {
        [Key]
        public int RatingId { get; set; }
        public int PartnerID { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Before { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal After { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
    }
    public class Package
    {
        [Key]
        public int id { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal width { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal length { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal height { get; set; }
    }
    public class Partner
    {
        [Key]
        public int PartnerID { get; set; }
        public string Type { get; set; }
        public string CompanyName { get; set; }
        public string LegalAddress { get; set; }
        public string INN { get; set; }
        public string DirectorFullName { get; set; }
        public string? PhoneNumber { get; set; } = null;
        public string? Email { get; set; } = null;
        public byte[]? Logo { get; set; } = null;
        [Column(TypeName = "decimal(10, 2)")]
        public decimal CurrentRating { get; set; }
    }
    public class Material
    {
        [Key]
        public int MaterialId { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public int PackageSize { get; set; }
        public string UnitOfMeasurement { get; set; }
        public string? Description { get; set; } = null;
        public byte[]? Image { get; set; } = null;
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal MinimalAmount { get; set; }
    }
    public class SupplyHistory
    {
        [Key]
        public int SupplyId { get; set; }
        public int MaterialOnStorageID { get; set; }
        public int DealerID { get; set; }
        [Column(TypeName = "decimal(10, 2)")]

        public decimal Amount { get; set; }
        public DateTime date { get; set; }
    }
}