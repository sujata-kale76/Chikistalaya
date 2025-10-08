using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class Second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    AdminID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.AdminID);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    CountryID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.CountryID);
                });

            migrationBuilder.CreateTable(
                name: "Medicines",
                columns: table => new
                {
                    MedicineID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MfgName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BatchNo = table.Column<long>(type: "bigint", nullable: false),
                    MedicineType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medicines", x => x.MedicineID);
                });

            migrationBuilder.CreateTable(
                name: "Taxes",
                columns: table => new
                {
                    TaxID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaxName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaxPercetage = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Taxes", x => x.TaxID);
                });

            migrationBuilder.CreateTable(
                name: "Treatments",
                columns: table => new
                {
                    TreatmentID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TreatmentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TreatmentDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TreatmentUserFullFor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsProcedure = table.Column<bool>(type: "bit", nullable: false),
                    Duration = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Treatments", x => x.TreatmentID);
                });

            migrationBuilder.CreateTable(
                name: "States",
                columns: table => new
                {
                    StateID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_States", x => x.StateID);
                    table.ForeignKey(
                        name: "FK_States_Countries_CountryID",
                        column: x => x.CountryID,
                        principalTable: "Countries",
                        principalColumn: "CountryID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TreatmentPhotos",
                columns: table => new
                {
                    TreatmentPhotoID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhotoTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TreatmentID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreatmentPhotos", x => x.TreatmentPhotoID);
                    table.ForeignKey(
                        name: "FK_TreatmentPhotos_Treatments_TreatmentID",
                        column: x => x.TreatmentID,
                        principalTable: "Treatments",
                        principalColumn: "TreatmentID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TreatmentProcedures",
                columns: table => new
                {
                    TreatmentProcedureID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcedureTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcedureDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Restriction = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DurationInHours = table.Column<long>(type: "bigint", nullable: false),
                    IsStrayRequired = table.Column<bool>(type: "bit", nullable: false),
                    TreatmentID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreatmentProcedures", x => x.TreatmentProcedureID);
                    table.ForeignKey(
                        name: "FK_TreatmentProcedures_Treatments_TreatmentID",
                        column: x => x.TreatmentID,
                        principalTable: "Treatments",
                        principalColumn: "TreatmentID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    CityID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StateID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.CityID);
                    table.ForeignKey(
                        name: "FK_Cities_States_StateID",
                        column: x => x.StateID,
                        principalTable: "States",
                        principalColumn: "StateID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Chikitsalayas",
                columns: table => new
                {
                    ChikitsalayaID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChikitsalayaName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogoFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstablishmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CityID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chikitsalayas", x => x.ChikitsalayaID);
                    table.ForeignKey(
                        name: "FK_Chikitsalayas_Cities_CityID",
                        column: x => x.CityID,
                        principalTable: "Cities",
                        principalColumn: "CityID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OccupationName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CityID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                    table.ForeignKey(
                        name: "FK_Users_Cities_CityID",
                        column: x => x.CityID,
                        principalTable: "Cities",
                        principalColumn: "CityID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Buildings",
                columns: table => new
                {
                    BuildingID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuildingName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChikitsalayaID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Buildings", x => x.BuildingID);
                    table.ForeignKey(
                        name: "FK_Buildings_Chikitsalayas_ChikitsalayaID",
                        column: x => x.ChikitsalayaID,
                        principalTable: "Chikitsalayas",
                        principalColumn: "ChikitsalayaID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChikitsalayaManagers",
                columns: table => new
                {
                    ChikitsalayaManagerID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JoinDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChikitsalayaID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChikitsalayaManagers", x => x.ChikitsalayaManagerID);
                    table.ForeignKey(
                        name: "FK_ChikitsalayaManagers_Chikitsalayas_ChikitsalayaID",
                        column: x => x.ChikitsalayaID,
                        principalTable: "Chikitsalayas",
                        principalColumn: "ChikitsalayaID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    DoctorID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JoinDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PhotoPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChikitsalayaID = table.Column<long>(type: "bigint", nullable: false),
                    CityID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.DoctorID);
                    table.ForeignKey(
                        name: "FK_Doctors_Chikitsalayas_ChikitsalayaID",
                        column: x => x.ChikitsalayaID,
                        principalTable: "Chikitsalayas",
                        principalColumn: "ChikitsalayaID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Doctors_Cities_CityID",
                        column: x => x.CityID,
                        principalTable: "Cities",
                        principalColumn: "CityID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoomCategories",
                columns: table => new
                {
                    RoomCategoryID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomCategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChikitsalayaID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomCategories", x => x.RoomCategoryID);
                    table.ForeignKey(
                        name: "FK_RoomCategories_Chikitsalayas_ChikitsalayaID",
                        column: x => x.ChikitsalayaID,
                        principalTable: "Chikitsalayas",
                        principalColumn: "ChikitsalayaID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TreatmentPackages",
                columns: table => new
                {
                    TreatmentPackageID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PackageTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PackageDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ChikitsalayaID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreatmentPackages", x => x.TreatmentPackageID);
                    table.ForeignKey(
                        name: "FK_TreatmentPackages_Chikitsalayas_ChikitsalayaID",
                        column: x => x.ChikitsalayaID,
                        principalTable: "Chikitsalayas",
                        principalColumn: "ChikitsalayaID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackageOrders",
                columns: table => new
                {
                    PackageOrderID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    PaymentMode = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageOrders", x => x.PackageOrderID);
                    table.ForeignKey(
                        name: "FK_PackageOrders_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Floors",
                columns: table => new
                {
                    FloorID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FloorNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BuildingID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Floors", x => x.FloorID);
                    table.ForeignKey(
                        name: "FK_Floors_Buildings_BuildingID",
                        column: x => x.BuildingID,
                        principalTable: "Buildings",
                        principalColumn: "BuildingID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DoctorProfiles",
                columns: table => new
                {
                    DoctorProfileID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AchivementTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AchivementDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AchivementDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoctorID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorProfiles", x => x.DoctorProfileID);
                    table.ForeignKey(
                        name: "FK_DoctorProfiles_Doctors_DoctorID",
                        column: x => x.DoctorID,
                        principalTable: "Doctors",
                        principalColumn: "DoctorID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TreatmentPackageDets",
                columns: table => new
                {
                    TreatmentPackageDetID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Qty = table.Column<long>(type: "bigint", nullable: false),
                    Duration = table.Column<long>(type: "bigint", nullable: false),
                    TreatmentPackageID = table.Column<long>(type: "bigint", nullable: false),
                    TreatmentID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreatmentPackageDets", x => x.TreatmentPackageDetID);
                    table.ForeignKey(
                        name: "FK_TreatmentPackageDets_TreatmentPackages_TreatmentPackageID",
                        column: x => x.TreatmentPackageID,
                        principalTable: "TreatmentPackages",
                        principalColumn: "TreatmentPackageID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TreatmentPackageDets_Treatments_TreatmentID",
                        column: x => x.TreatmentID,
                        principalTable: "Treatments",
                        principalColumn: "TreatmentID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserCarts",
                columns: table => new
                {
                    UserCartID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Qty = table.Column<long>(type: "bigint", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UserID = table.Column<long>(type: "bigint", nullable: false),
                    TreatmentPackageID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserCarts", x => x.UserCartID);
                    table.ForeignKey(
                        name: "FK_UserCarts_TreatmentPackages_TreatmentPackageID",
                        column: x => x.TreatmentPackageID,
                        principalTable: "TreatmentPackages",
                        principalColumn: "TreatmentPackageID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserCarts_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    AppointmentID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoctorID = table.Column<long>(type: "bigint", nullable: false),
                    PackageOrderID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.AppointmentID);
                    table.ForeignKey(
                        name: "FK_Appointments_Doctors_DoctorID",
                        column: x => x.DoctorID,
                        principalTable: "Doctors",
                        principalColumn: "DoctorID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_PackageOrders_PackageOrderID",
                        column: x => x.PackageOrderID,
                        principalTable: "PackageOrders",
                        principalColumn: "PackageOrderID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackageOrderDets",
                columns: table => new
                {
                    PackageOrderDetID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Qty = table.Column<long>(type: "bigint", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PackageOrderID = table.Column<long>(type: "bigint", nullable: false),
                    TreatmentPackageID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageOrderDets", x => x.PackageOrderDetID);
                    table.ForeignKey(
                        name: "FK_PackageOrderDets_PackageOrders_PackageOrderID",
                        column: x => x.PackageOrderID,
                        principalTable: "PackageOrders",
                        principalColumn: "PackageOrderID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackageOrderDets_TreatmentPackages_TreatmentPackageID",
                        column: x => x.TreatmentPackageID,
                        principalTable: "TreatmentPackages",
                        principalColumn: "TreatmentPackageID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackageOrderPatients",
                columns: table => new
                {
                    PackageOrderPatientID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientFullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    Age = table.Column<long>(type: "bigint", nullable: false),
                    ProblemDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PatientContactNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PackageOrderID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageOrderPatients", x => x.PackageOrderPatientID);
                    table.ForeignKey(
                        name: "FK_PackageOrderPatients_PackageOrders_PackageOrderID",
                        column: x => x.PackageOrderID,
                        principalTable: "PackageOrders",
                        principalColumn: "PackageOrderID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "packageOrderpayments",
                columns: table => new
                {
                    PackageOrderpaymentID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMode = table.Column<int>(type: "int", nullable: false),
                    PackageOrderID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_packageOrderpayments", x => x.PackageOrderpaymentID);
                    table.ForeignKey(
                        name: "FK_packageOrderpayments_PackageOrders_PackageOrderID",
                        column: x => x.PackageOrderID,
                        principalTable: "PackageOrders",
                        principalColumn: "PackageOrderID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    RoomID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FloorID = table.Column<long>(type: "bigint", nullable: false),
                    RoomCategoryID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.RoomID);
                    table.ForeignKey(
                        name: "FK_Rooms_Floors_FloorID",
                        column: x => x.FloorID,
                        principalTable: "Floors",
                        principalColumn: "FloorID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Rooms_RoomCategories_RoomCategoryID",
                        column: x => x.RoomCategoryID,
                        principalTable: "RoomCategories",
                        principalColumn: "RoomCategoryID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CasePapers",
                columns: table => new
                {
                    CasePaperID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CasePaperDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Diagonosis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Problem = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CasePapers", x => x.CasePaperID);
                    table.ForeignKey(
                        name: "FK_CasePapers_Appointments_AppointmentID",
                        column: x => x.AppointmentID,
                        principalTable: "Appointments",
                        principalColumn: "AppointmentID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Beds",
                columns: table => new
                {
                    BedID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BedNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoomID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Beds", x => x.BedID);
                    table.ForeignKey(
                        name: "FK_Beds_Rooms_RoomID",
                        column: x => x.RoomID,
                        principalTable: "Rooms",
                        principalColumn: "RoomID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CasePaperMedicines",
                columns: table => new
                {
                    CasePaperMedicineID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Qty = table.Column<long>(type: "bigint", nullable: false),
                    Dosage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Frequency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CasePaperID = table.Column<long>(type: "bigint", nullable: false),
                    MedicineID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CasePaperMedicines", x => x.CasePaperMedicineID);
                    table.ForeignKey(
                        name: "FK_CasePaperMedicines_CasePapers_CasePaperID",
                        column: x => x.CasePaperID,
                        principalTable: "CasePapers",
                        principalColumn: "CasePaperID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CasePaperMedicines_Medicines_MedicineID",
                        column: x => x.MedicineID,
                        principalTable: "Medicines",
                        principalColumn: "MedicineID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CasePaperProcedures",
                columns: table => new
                {
                    CasePaperProcedureID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcedureStepTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcedureStepDetail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcedureDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcedureFor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResultOfProcedure = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CasePaperID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CasePaperProcedures", x => x.CasePaperProcedureID);
                    table.ForeignKey(
                        name: "FK_CasePaperProcedures_CasePapers_CasePaperID",
                        column: x => x.CasePaperID,
                        principalTable: "CasePapers",
                        principalColumn: "CasePaperID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "AdminID", "EmailID", "FirstName", "LastName", "MobileNo", "Password" },
                values: new object[] { 1L, "sujata@gmail.com", "Sujata", "Kale", "9021757376", "abcd" });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_DoctorID",
                table: "Appointments",
                column: "DoctorID");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PackageOrderID",
                table: "Appointments",
                column: "PackageOrderID");

            migrationBuilder.CreateIndex(
                name: "IX_Beds_RoomID",
                table: "Beds",
                column: "RoomID");

            migrationBuilder.CreateIndex(
                name: "IX_Buildings_ChikitsalayaID",
                table: "Buildings",
                column: "ChikitsalayaID");

            migrationBuilder.CreateIndex(
                name: "IX_CasePaperMedicines_CasePaperID",
                table: "CasePaperMedicines",
                column: "CasePaperID");

            migrationBuilder.CreateIndex(
                name: "IX_CasePaperMedicines_MedicineID",
                table: "CasePaperMedicines",
                column: "MedicineID");

            migrationBuilder.CreateIndex(
                name: "IX_CasePaperProcedures_CasePaperID",
                table: "CasePaperProcedures",
                column: "CasePaperID");

            migrationBuilder.CreateIndex(
                name: "IX_CasePapers_AppointmentID",
                table: "CasePapers",
                column: "AppointmentID");

            migrationBuilder.CreateIndex(
                name: "IX_ChikitsalayaManagers_ChikitsalayaID",
                table: "ChikitsalayaManagers",
                column: "ChikitsalayaID");

            migrationBuilder.CreateIndex(
                name: "IX_Chikitsalayas_CityID",
                table: "Chikitsalayas",
                column: "CityID");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_StateID",
                table: "Cities",
                column: "StateID");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorProfiles_DoctorID",
                table: "DoctorProfiles",
                column: "DoctorID");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_ChikitsalayaID",
                table: "Doctors",
                column: "ChikitsalayaID");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_CityID",
                table: "Doctors",
                column: "CityID");

            migrationBuilder.CreateIndex(
                name: "IX_Floors_BuildingID",
                table: "Floors",
                column: "BuildingID");

            migrationBuilder.CreateIndex(
                name: "IX_PackageOrderDets_PackageOrderID",
                table: "PackageOrderDets",
                column: "PackageOrderID");

            migrationBuilder.CreateIndex(
                name: "IX_PackageOrderDets_TreatmentPackageID",
                table: "PackageOrderDets",
                column: "TreatmentPackageID");

            migrationBuilder.CreateIndex(
                name: "IX_PackageOrderPatients_PackageOrderID",
                table: "PackageOrderPatients",
                column: "PackageOrderID");

            migrationBuilder.CreateIndex(
                name: "IX_packageOrderpayments_PackageOrderID",
                table: "packageOrderpayments",
                column: "PackageOrderID");

            migrationBuilder.CreateIndex(
                name: "IX_PackageOrders_UserID",
                table: "PackageOrders",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_RoomCategories_ChikitsalayaID",
                table: "RoomCategories",
                column: "ChikitsalayaID");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_FloorID",
                table: "Rooms",
                column: "FloorID");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomCategoryID",
                table: "Rooms",
                column: "RoomCategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_States_CountryID",
                table: "States",
                column: "CountryID");

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentPackageDets_TreatmentID",
                table: "TreatmentPackageDets",
                column: "TreatmentID");

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentPackageDets_TreatmentPackageID",
                table: "TreatmentPackageDets",
                column: "TreatmentPackageID");

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentPackages_ChikitsalayaID",
                table: "TreatmentPackages",
                column: "ChikitsalayaID");

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentPhotos_TreatmentID",
                table: "TreatmentPhotos",
                column: "TreatmentID");

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentProcedures_TreatmentID",
                table: "TreatmentProcedures",
                column: "TreatmentID");

            migrationBuilder.CreateIndex(
                name: "IX_UserCarts_TreatmentPackageID",
                table: "UserCarts",
                column: "TreatmentPackageID");

            migrationBuilder.CreateIndex(
                name: "IX_UserCarts_UserID",
                table: "UserCarts",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CityID",
                table: "Users",
                column: "CityID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropTable(
                name: "Beds");

            migrationBuilder.DropTable(
                name: "CasePaperMedicines");

            migrationBuilder.DropTable(
                name: "CasePaperProcedures");

            migrationBuilder.DropTable(
                name: "ChikitsalayaManagers");

            migrationBuilder.DropTable(
                name: "DoctorProfiles");

            migrationBuilder.DropTable(
                name: "PackageOrderDets");

            migrationBuilder.DropTable(
                name: "PackageOrderPatients");

            migrationBuilder.DropTable(
                name: "packageOrderpayments");

            migrationBuilder.DropTable(
                name: "Taxes");

            migrationBuilder.DropTable(
                name: "TreatmentPackageDets");

            migrationBuilder.DropTable(
                name: "TreatmentPhotos");

            migrationBuilder.DropTable(
                name: "TreatmentProcedures");

            migrationBuilder.DropTable(
                name: "UserCarts");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Medicines");

            migrationBuilder.DropTable(
                name: "CasePapers");

            migrationBuilder.DropTable(
                name: "Treatments");

            migrationBuilder.DropTable(
                name: "TreatmentPackages");

            migrationBuilder.DropTable(
                name: "Floors");

            migrationBuilder.DropTable(
                name: "RoomCategories");

            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "Buildings");

            migrationBuilder.DropTable(
                name: "Doctors");

            migrationBuilder.DropTable(
                name: "PackageOrders");

            migrationBuilder.DropTable(
                name: "Chikitsalayas");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "States");

            migrationBuilder.DropTable(
                name: "Countries");
        }
    }
}
