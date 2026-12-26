using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261226000100_InitialCreate")]
public class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE [Users] (
                [UserId] INT IDENTITY(1,1) NOT NULL,
                [Username] NVARCHAR(50) NOT NULL,
                [PasswordHash] NVARCHAR(MAX) NOT NULL,
                [FullName] NVARCHAR(100) NOT NULL,
                [Role] NVARCHAR(50) NOT NULL,
                [IsActive] BIT NOT NULL DEFAULT 1,
                CONSTRAINT [PK_Users] PRIMARY KEY ([UserId]),
                CONSTRAINT [AK_Users_Username] UNIQUE ([Username])
            );
            """);
        migrationBuilder.Sql("""
            CREATE TABLE [Categories] (
                [CategoryId] INT IDENTITY(1,1) NOT NULL,
                [CategoryName] NVARCHAR(100) NOT NULL,
                [Description] NVARCHAR(255) NULL,
                CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId])
            );
            """);
        migrationBuilder.Sql("""
            CREATE UNIQUE INDEX [IX_Categories_CategoryName] ON [Categories] ([CategoryName]);
            """);
        migrationBuilder.Sql("""
            CREATE TABLE [Products] (
                [ProductId] INT IDENTITY(1,1) NOT NULL,
                [Barcode] VARCHAR(50) NOT NULL,
                [ProductName] NVARCHAR(150) NOT NULL,
                [CategoryId] INT NOT NULL,
                [CostPrice] DECIMAL(18,2) NOT NULL,
                [SellingPrice] DECIMAL(18,2) NOT NULL,
                [StockQuantity] INT NOT NULL,
                [Unit] NVARCHAR(20) NOT NULL,
                CONSTRAINT [PK_Products] PRIMARY KEY ([ProductId]),
                CONSTRAINT [CK_Products_CostPrice] CHECK ([CostPrice] >= 0),
                CONSTRAINT [CK_Products_SellingPrice] CHECK ([SellingPrice] >= 0),
                CONSTRAINT [CK_Products_StockQuantity] CHECK ([StockQuantity] >= 0),
                CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([CategoryId])
            );
            """);
        migrationBuilder.Sql("""
            CREATE UNIQUE INDEX [IX_Products_Barcode] ON [Products] ([Barcode]);
            """);
        migrationBuilder.Sql("""
            CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
            """);
        migrationBuilder.Sql("""
            CREATE TABLE [Customers] (
                [CustomerId] INT IDENTITY(1,1) NOT NULL,
                [CustomerName] NVARCHAR(100) NOT NULL,
                [PhoneNumber] VARCHAR(15) NOT NULL,
                [Address] NVARCHAR(200) NULL,
                [RewardPoints] INT NOT NULL DEFAULT 0,
                [MembershipRank] NVARCHAR(50) NOT NULL DEFAULT N'Chuẩn',
                CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
            );
            """);
        migrationBuilder.Sql("""
            CREATE UNIQUE INDEX [IX_Customers_PhoneNumber] ON [Customers] ([PhoneNumber]);
            """);
        migrationBuilder.Sql("""
            CREATE TABLE [Orders] (
                [OrderId] INT IDENTITY(1,1) NOT NULL,
                [OrderCode] VARCHAR(50) NOT NULL,
                [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
                [CashierUsername] NVARCHAR(50) NOT NULL,
                [CustomerId] INT NOT NULL,
                [TotalItems] INT NOT NULL,
                [FinalAmount] DECIMAL(18,2) NOT NULL,
                [RewardPoints] INT NOT NULL DEFAULT 0,
                CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
                CONSTRAINT [FK_Orders_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([CustomerId]),
                CONSTRAINT [FK_Orders_Users_CashierUsername] FOREIGN KEY ([CashierUsername]) REFERENCES [Users] ([Username])
            );
            """);
        migrationBuilder.Sql("""
            CREATE UNIQUE INDEX [IX_Orders_OrderCode] ON [Orders] ([OrderCode]);
            """);
        migrationBuilder.Sql("""
            CREATE INDEX [IX_Orders_CustomerId] ON [Orders] ([CustomerId]);
            """);
        migrationBuilder.Sql("""
            CREATE INDEX [IX_Orders_CashierUsername] ON [Orders] ([CashierUsername]);
            """);
        migrationBuilder.Sql("""
            CREATE TABLE [OrderDetails] (
                [OrderDetailId] INT IDENTITY(1,1) NOT NULL,
                [OrderId] INT NOT NULL,
                [ProductId] INT NOT NULL,
                [Quantity] INT NOT NULL,
                [UnitPrice] DECIMAL(18,2) NOT NULL,
                [LineTotal] DECIMAL(18,2) NOT NULL,
                CONSTRAINT [PK_OrderDetails] PRIMARY KEY ([OrderDetailId]),
                CONSTRAINT [CK_OrderDetails_Quantity] CHECK ([Quantity] > 0),
                CONSTRAINT [CK_OrderDetails_LineTotal] CHECK ([LineTotal] = [Quantity] * [UnitPrice]),
                CONSTRAINT [FK_OrderDetails_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([OrderId]),
                CONSTRAINT [FK_OrderDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId])
            );
            """);
        migrationBuilder.Sql("""
            CREATE INDEX [IX_OrderDetails_OrderId] ON [OrderDetails] ([OrderId]);
            """);
        migrationBuilder.Sql("""
            CREATE INDEX [IX_OrderDetails_ProductId] ON [OrderDetails] ([ProductId]);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("OrderDetails");
        migrationBuilder.DropTable("Orders");
        migrationBuilder.DropTable("Customers");
        migrationBuilder.DropTable("Products");
        migrationBuilder.DropTable("Categories");
        migrationBuilder.DropTable("Users");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder) => InitialCreateModel.Build(modelBuilder);
}
