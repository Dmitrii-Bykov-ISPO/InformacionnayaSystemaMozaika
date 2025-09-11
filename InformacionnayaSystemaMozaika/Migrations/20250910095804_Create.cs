using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Предприятие_Мозайка.Migrations
{
    /// <inheritdoc />
    public partial class Create : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccessLevel",
                columns: table => new
                {
                    LevelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Door = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessLevel", x => x.LevelId);
                });

            migrationBuilder.CreateTable(
                name: "Dealer",
                columns: table => new
                {
                    DealerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    INN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dealer", x => x.DealerId);
                });

            migrationBuilder.CreateTable(
                name: "Material",
                columns: table => new
                {
                    MaterialId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PackageSize = table.Column<int>(type: "int", nullable: false),
                    UnitOfMeasurement = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    MinimalAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Material", x => x.MaterialId);
                });

            migrationBuilder.CreateTable(
                name: "Package",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    width = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    length = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    height = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Partner",
                columns: table => new
                {
                    PartnerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LegalAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    INN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DirectorFullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Logo = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    CurrentRating = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Partner", x => x.PartnerID);
                });

            migrationBuilder.CreateTable(
                name: "Storage",
                columns: table => new
                {
                    StorageID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    address = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Storage", x => x.StorageID);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    ProductArticle = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    MinimalPriceForPartner = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    WeightWithoutPackage = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    WeightWithPackage = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    QualitySertificate = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    QualityStandards = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TimeToCreate = table.Column<TimeOnly>(type: "time", nullable: false),
                    PrimeCost = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.ProductArticle);
                    table.ForeignKey(
                        name: "FK_Product_Package_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Package",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RatingHistory",
                columns: table => new
                {
                    RatingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartnerID = table.Column<int>(type: "int", nullable: false),
                    Before = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    After = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RatingHistory", x => x.RatingId);
                    table.ForeignKey(
                        name: "FK_RatingHistory_Partner_PartnerID",
                        column: x => x.PartnerID,
                        principalTable: "Partner",
                        principalColumn: "PartnerID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SellLocations",
                columns: table => new
                {
                    LocationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartnerId = table.Column<int>(type: "int", nullable: false),
                    LegalAddress = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellLocations", x => x.LocationID);
                    table.ForeignKey(
                        name: "FK_SellLocations_Partner_PartnerId",
                        column: x => x.PartnerId,
                        principalTable: "Partner",
                        principalColumn: "PartnerID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaterialOnStorage",
                columns: table => new
                {
                    MaterialOnStorageID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaterialID = table.Column<int>(type: "int", nullable: false),
                    StorageId = table.Column<int>(type: "int", nullable: false),
                    ReservedAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TotalOnStorage = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    FreeLeft = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialOnStorage", x => x.MaterialOnStorageID);
                    table.ForeignKey(
                        name: "FK_MaterialOnStorage_Material_MaterialID",
                        column: x => x.MaterialID,
                        principalTable: "Material",
                        principalColumn: "MaterialId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialOnStorage_Storage_StorageId",
                        column: x => x.StorageId,
                        principalTable: "Storage",
                        principalColumn: "StorageID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductMaterials",
                columns: table => new
                {
                    MaterialId = table.Column<int>(type: "int", nullable: false),
                    ProductArticle = table.Column<int>(type: "int", nullable: false),
                    MaterialAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductMaterials", x => new { x.MaterialId, x.ProductArticle });
                    table.ForeignKey(
                        name: "FK_ProductMaterials_Material_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Material",
                        principalColumn: "MaterialId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductMaterials_Product_ProductArticle",
                        column: x => x.ProductArticle,
                        principalTable: "Product",
                        principalColumn: "ProductArticle",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SellHistory",
                columns: table => new
                {
                    SellID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartnerID = table.Column<int>(type: "int", nullable: false),
                    ProductArticle = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellHistory", x => x.SellID);
                    table.ForeignKey(
                        name: "FK_SellHistory_Partner_PartnerID",
                        column: x => x.PartnerID,
                        principalTable: "Partner",
                        principalColumn: "PartnerID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SellHistory_Product_ProductArticle",
                        column: x => x.ProductArticle,
                        principalTable: "Product",
                        principalColumn: "ProductArticle",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Workshop",
                columns: table => new
                {
                    WorkshopId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductArticle = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workshop", x => x.WorkshopId);
                    table.ForeignKey(
                        name: "FK_Workshop_Product_ProductArticle",
                        column: x => x.ProductArticle,
                        principalTable: "Product",
                        principalColumn: "ProductArticle",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SupplyHistory",
                columns: table => new
                {
                    SupplyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaterialOnStorageID = table.Column<int>(type: "int", nullable: false),
                    DealerID = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplyHistory", x => x.SupplyId);
                    table.ForeignKey(
                        name: "FK_SupplyHistory_Dealer_DealerID",
                        column: x => x.DealerID,
                        principalTable: "Dealer",
                        principalColumn: "DealerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplyHistory_MaterialOnStorage_MaterialOnStorageID",
                        column: x => x.MaterialOnStorageID,
                        principalTable: "MaterialOnStorage",
                        principalColumn: "MaterialOnStorageID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Employee",
                columns: table => new
                {
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bday = table.Column<DateOnly>(type: "date", nullable: false),
                    PassportData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankRequisites = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasFamily = table.Column<bool>(type: "bit", nullable: false),
                    HealthStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkshopId = table.Column<int>(type: "int", nullable: true),
                    Login = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employee", x => x.EmployeeId);
                    table.ForeignKey(
                        name: "FK_Employee_Workshop_WorkshopId",
                        column: x => x.WorkshopId,
                        principalTable: "Workshop",
                        principalColumn: "WorkshopId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Applications",
                columns: table => new
                {
                    ApplicationsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartnerId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductArticle = table.Column<int>(type: "int", nullable: false),
                    ProductAmount = table.Column<int>(type: "int", nullable: false),
                    DeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Cost = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ManagerId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applications", x => x.ApplicationsID);
                    table.ForeignKey(
                        name: "FK_Applications_Employee_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "Employee",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Applications_Partner_PartnerId",
                        column: x => x.PartnerId,
                        principalTable: "Partner",
                        principalColumn: "PartnerID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Applications_Product_ProductArticle",
                        column: x => x.ProductArticle,
                        principalTable: "Product",
                        principalColumn: "ProductArticle",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAccessLevel",
                columns: table => new
                {
                    EmployeeAccessLevelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LevelId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeAccessLevel", x => x.EmployeeAccessLevelId);
                    table.ForeignKey(
                        name: "FK_EmployeeAccessLevel_AccessLevel_LevelId",
                        column: x => x.LevelId,
                        principalTable: "AccessLevel",
                        principalColumn: "LevelId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmployeeAccessLevel_Employee_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employee",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeMoveHistory",
                columns: table => new
                {
                    EmployeeMoveHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeAccessLevelId = table.Column<int>(type: "int", nullable: false),
                    date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MoveType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeMoveHistory", x => x.EmployeeMoveHistoryId);
                    table.ForeignKey(
                        name: "FK_EmployeeMoveHistory_EmployeeAccessLevel_EmployeeAccessLevelId",
                        column: x => x.EmployeeAccessLevelId,
                        principalTable: "EmployeeAccessLevel",
                        principalColumn: "EmployeeAccessLevelId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Applications_ManagerId",
                table: "Applications",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_PartnerId",
                table: "Applications",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_ProductArticle",
                table: "Applications",
                column: "ProductArticle");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_WorkshopId",
                table: "Employee",
                column: "WorkshopId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAccessLevel_EmployeeId",
                table: "EmployeeAccessLevel",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAccessLevel_LevelId",
                table: "EmployeeAccessLevel",
                column: "LevelId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeMoveHistory_EmployeeAccessLevelId",
                table: "EmployeeMoveHistory",
                column: "EmployeeAccessLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialOnStorage_MaterialID",
                table: "MaterialOnStorage",
                column: "MaterialID");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialOnStorage_StorageId",
                table: "MaterialOnStorage",
                column: "StorageId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_PackageId",
                table: "Product",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductMaterials_ProductArticle",
                table: "ProductMaterials",
                column: "ProductArticle");

            migrationBuilder.CreateIndex(
                name: "IX_RatingHistory_PartnerID",
                table: "RatingHistory",
                column: "PartnerID");

            migrationBuilder.CreateIndex(
                name: "IX_SellHistory_PartnerID",
                table: "SellHistory",
                column: "PartnerID");

            migrationBuilder.CreateIndex(
                name: "IX_SellHistory_ProductArticle",
                table: "SellHistory",
                column: "ProductArticle");

            migrationBuilder.CreateIndex(
                name: "IX_SellLocations_PartnerId",
                table: "SellLocations",
                column: "PartnerId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplyHistory_DealerID",
                table: "SupplyHistory",
                column: "DealerID");

            migrationBuilder.CreateIndex(
                name: "IX_SupplyHistory_MaterialOnStorageID",
                table: "SupplyHistory",
                column: "MaterialOnStorageID");

            migrationBuilder.CreateIndex(
                name: "IX_Workshop_ProductArticle",
                table: "Workshop",
                column: "ProductArticle");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Applications");

            migrationBuilder.DropTable(
                name: "EmployeeMoveHistory");

            migrationBuilder.DropTable(
                name: "ProductMaterials");

            migrationBuilder.DropTable(
                name: "RatingHistory");

            migrationBuilder.DropTable(
                name: "SellHistory");

            migrationBuilder.DropTable(
                name: "SellLocations");

            migrationBuilder.DropTable(
                name: "SupplyHistory");

            migrationBuilder.DropTable(
                name: "EmployeeAccessLevel");

            migrationBuilder.DropTable(
                name: "Partner");

            migrationBuilder.DropTable(
                name: "Dealer");

            migrationBuilder.DropTable(
                name: "MaterialOnStorage");

            migrationBuilder.DropTable(
                name: "AccessLevel");

            migrationBuilder.DropTable(
                name: "Employee");

            migrationBuilder.DropTable(
                name: "Material");

            migrationBuilder.DropTable(
                name: "Storage");

            migrationBuilder.DropTable(
                name: "Workshop");

            migrationBuilder.DropTable(
                name: "Product");

            migrationBuilder.DropTable(
                name: "Package");
        }
    }
}
