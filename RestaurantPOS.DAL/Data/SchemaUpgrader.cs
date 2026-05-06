using Microsoft.EntityFrameworkCore;

namespace RestaurantPOS.DAL.Data
{
    /// <summary>
    /// Applies idempotent schema additions to an existing database so users
    /// upgrading from Phase 1 don't need to drop their data. For fresh DBs,
    /// EF's EnsureCreated has already produced the up-to-date schema and these
    /// statements are no-ops.
    /// </summary>
    public static class SchemaUpgrader
    {
        public static async Task UpgradeAsync(AppDbContext db)
        {
            const string sql = @"
IF COL_LENGTH('Orders', 'PaymentStatus') IS NULL
    ALTER TABLE Orders ADD PaymentStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Orders_PaymentStatus DEFAULT 'Pending';

IF COL_LENGTH('Orders', 'SubTotal') IS NULL
    ALTER TABLE Orders ADD SubTotal DECIMAL(12,2) NOT NULL CONSTRAINT DF_Orders_SubTotal DEFAULT 0;

IF COL_LENGTH('Orders', 'TaxAmount') IS NULL
    ALTER TABLE Orders ADD TaxAmount DECIMAL(12,2) NOT NULL CONSTRAINT DF_Orders_TaxAmount DEFAULT 0;

IF COL_LENGTH('Orders', 'DiscountAmount') IS NULL
    ALTER TABLE Orders ADD DiscountAmount DECIMAL(12,2) NOT NULL CONSTRAINT DF_Orders_DiscountAmount DEFAULT 0;

IF OBJECT_ID('Payments', 'U') IS NULL
BEGIN
    CREATE TABLE Payments (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        OrderId INT NOT NULL,
        Method NVARCHAR(20) NOT NULL,
        Amount DECIMAL(12,2) NOT NULL,
        Tendered DECIMAL(12,2) NOT NULL CONSTRAINT DF_Payments_Tendered DEFAULT 0,
        ChangeAmount DECIMAL(12,2) NOT NULL CONSTRAINT DF_Payments_Change DEFAULT 0,
        Reference NVARCHAR(100) NULL,
        PaidAt DATETIME2 NOT NULL,
        CONSTRAINT FK_Payments_Orders FOREIGN KEY (OrderId) REFERENCES Orders(Id) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX IX_Payments_OrderId ON Payments(OrderId);
END
";
            await db.Database.ExecuteSqlRawAsync(sql);
        }
    }
}
