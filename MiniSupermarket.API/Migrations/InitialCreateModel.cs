using Microsoft.EntityFrameworkCore;

namespace MiniSupermarket.API.Migrations;

// Frozen model of the initial migration. Future migrations may replace the snapshot.
internal static class InitialCreateModel
{
    internal static void Build(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.11")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);
        modelBuilder.UseIdentityColumns();
        modelBuilder.Entity("MiniSupermarket.API.Models.User", b =>
        {
            b.ToTable("Users");
            b.Property<int>("UserId").HasColumnType("int").ValueGeneratedOnAdd().UseIdentityColumn();
            b.Property<string>("Username").HasColumnType("nvarchar(50)").IsRequired().HasMaxLength(50);
            b.Property<string>("PasswordHash").HasColumnType("nvarchar(max)").IsRequired();
            b.Property<string>("FullName").HasColumnType("nvarchar(100)").IsRequired().HasMaxLength(100);
            b.Property<string>("Role").HasColumnType("nvarchar(50)").IsRequired().HasMaxLength(50);
            b.Property<bool>("IsActive").HasColumnType("bit").HasDefaultValue(true);
            b.HasKey("UserId");
            b.HasAlternateKey("Username");
        });
        modelBuilder.Entity("MiniSupermarket.API.Models.Category", b =>
        {
            b.ToTable("Categories");
            b.Property<int>("CategoryId").HasColumnType("int").ValueGeneratedOnAdd().UseIdentityColumn();
            b.Property<string>("CategoryName").HasColumnType("nvarchar(100)").IsRequired().HasMaxLength(100);
            b.Property<string>("Description").HasColumnType("nvarchar(255)").HasMaxLength(255);
            b.HasKey("CategoryId");
            b.HasIndex("CategoryName").IsUnique();
        });
        modelBuilder.Entity("MiniSupermarket.API.Models.Product", b =>
        {
            b.ToTable("Products", t =>
            {
                t.HasCheckConstraint("CK_Products_CostPrice", "[CostPrice] >= 0");
                t.HasCheckConstraint("CK_Products_SellingPrice", "[SellingPrice] >= 0");
                t.HasCheckConstraint("CK_Products_StockQuantity", "[StockQuantity] >= 0");
            });
            b.Property<int>("ProductId").HasColumnType("int").ValueGeneratedOnAdd().UseIdentityColumn();
            b.Property<string>("Barcode").HasColumnType("varchar(50)").IsRequired().HasMaxLength(50).IsUnicode(false);
            b.Property<string>("ProductName").HasColumnType("nvarchar(150)").IsRequired().HasMaxLength(150);
            b.Property<int>("CategoryId").HasColumnType("int");
            b.Property<decimal>("CostPrice").HasColumnType("decimal(18,2)").HasPrecision(18, 2);
            b.Property<decimal>("SellingPrice").HasColumnType("decimal(18,2)").HasPrecision(18, 2);
            b.Property<int>("StockQuantity").HasColumnType("int");
            b.Property<string>("Unit").HasColumnType("nvarchar(20)").IsRequired().HasMaxLength(20);
            b.HasKey("ProductId");
            b.HasIndex("Barcode").IsUnique();
            b.HasIndex("CategoryId");
        });
        modelBuilder.Entity("MiniSupermarket.API.Models.Customer", b =>
        {
            b.ToTable("Customers");
            b.Property<int>("CustomerId").HasColumnType("int").ValueGeneratedOnAdd().UseIdentityColumn();
            b.Property<string>("CustomerName").HasColumnType("nvarchar(100)").IsRequired().HasMaxLength(100);
            b.Property<string>("PhoneNumber").HasColumnType("varchar(15)").IsRequired().HasMaxLength(15).IsUnicode(false);
            b.Property<string>("Address").HasColumnType("nvarchar(200)").HasMaxLength(200);
            b.Property<int>("RewardPoints").HasColumnType("int").HasDefaultValue(0);
            b.Property<string>("MembershipRank").HasColumnType("nvarchar(50)").IsRequired().HasMaxLength(50).HasDefaultValue("Chuẩn");
            b.HasKey("CustomerId");
            b.HasIndex("PhoneNumber").IsUnique();
        });
        modelBuilder.Entity("MiniSupermarket.API.Models.Order", b =>
        {
            b.ToTable("Orders");
            b.Property<int>("OrderId").HasColumnType("int").ValueGeneratedOnAdd().UseIdentityColumn();
            b.Property<string>("OrderCode").HasColumnType("varchar(50)").IsRequired().HasMaxLength(50).IsUnicode(false);
            b.Property<DateTime>("CreatedDate").HasColumnType("datetime").HasDefaultValueSql("GETDATE()");
            b.Property<string>("CashierUsername").HasColumnType("nvarchar(50)").IsRequired().HasMaxLength(50);
            b.Property<int>("CustomerId").HasColumnType("int");
            b.Property<int>("TotalItems").HasColumnType("int");
            b.Property<decimal>("FinalAmount").HasColumnType("decimal(18,2)").HasPrecision(18, 2);
            b.Property<int>("RewardPoints").HasColumnType("int").HasDefaultValue(0);
            b.HasKey("OrderId");
            b.HasIndex("OrderCode").IsUnique();
            b.HasIndex("CustomerId");
            b.HasIndex("CashierUsername");
        });
        modelBuilder.Entity("MiniSupermarket.API.Models.OrderDetail", b =>
        {
            b.ToTable("OrderDetails", t =>
            {
                t.HasCheckConstraint("CK_OrderDetails_Quantity", "[Quantity] > 0");
                t.HasCheckConstraint("CK_OrderDetails_LineTotal", "[LineTotal] = [Quantity] * [UnitPrice]");
            });
            b.Property<int>("OrderDetailId").HasColumnType("int").ValueGeneratedOnAdd().UseIdentityColumn();
            b.Property<int>("OrderId").HasColumnType("int");
            b.Property<int>("ProductId").HasColumnType("int");
            b.Property<int>("Quantity").HasColumnType("int");
            b.Property<decimal>("UnitPrice").HasColumnType("decimal(18,2)").HasPrecision(18, 2);
            b.Property<decimal>("LineTotal").HasColumnType("decimal(18,2)").HasPrecision(18, 2);
            b.HasKey("OrderDetailId");
            b.HasIndex("OrderId");
            b.HasIndex("ProductId");
        });
        modelBuilder.Entity("MiniSupermarket.API.Models.Product", b =>
        {
            b.HasOne("MiniSupermarket.API.Models.Category", null).WithMany().HasForeignKey("CategoryId").HasPrincipalKey("CategoryId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        });
        modelBuilder.Entity("MiniSupermarket.API.Models.Order", b =>
        {
            b.HasOne("MiniSupermarket.API.Models.Customer", null).WithMany().HasForeignKey("CustomerId").HasPrincipalKey("CustomerId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.HasOne("MiniSupermarket.API.Models.User", null).WithMany().HasForeignKey("CashierUsername").HasPrincipalKey("Username").OnDelete(DeleteBehavior.Restrict).IsRequired();
        });
        modelBuilder.Entity("MiniSupermarket.API.Models.OrderDetail", b =>
        {
            b.HasOne("MiniSupermarket.API.Models.Order", null).WithMany().HasForeignKey("OrderId").HasPrincipalKey("OrderId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.HasOne("MiniSupermarket.API.Models.Product", null).WithMany().HasForeignKey("ProductId").HasPrincipalKey("ProductId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        });
    }
}
