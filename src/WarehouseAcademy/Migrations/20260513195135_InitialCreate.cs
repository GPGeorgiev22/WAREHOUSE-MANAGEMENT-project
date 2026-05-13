using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WarehouseAcademy.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Lessons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    KeyConcepts = table.Column<string>(type: "TEXT", maxLength: 1500, nullable: false),
                    Summary = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    RelatedWarehouseConcepts = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lessons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalPoints = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 220, nullable: false),
                    OptionA = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    OptionB = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    OptionC = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    OptionD = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    CorrectAnswer = table.Column<string>(type: "TEXT", nullable: false),
                    Difficulty = table.Column<string>(type: "TEXT", nullable: false),
                    Points = table.Column<int>(type: "INTEGER", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questions_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TestId = table.Column<int>(type: "INTEGER", nullable: false),
                    StudentId = table.Column<int>(type: "INTEGER", nullable: false),
                    EarnedPoints = table.Column<int>(type: "INTEGER", nullable: false),
                    Percentage = table.Column<double>(type: "REAL", nullable: false),
                    Grade = table.Column<int>(type: "INTEGER", nullable: false),
                    CorrectAnswers = table.Column<int>(type: "INTEGER", nullable: false),
                    WrongAnswers = table.Column<int>(type: "INTEGER", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestResults_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestResults_Tests_TestId",
                        column: x => x.TestId,
                        principalTable: "Tests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TestQuestions",
                columns: table => new
                {
                    TestId = table.Column<int>(type: "INTEGER", nullable: false),
                    QuestionId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestQuestions", x => new { x.TestId, x.QuestionId });
                    table.ForeignKey(
                        name: "FK_TestQuestions_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestQuestions_Tests_TestId",
                        column: x => x.TestId,
                        principalTable: "Tests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "3a9ecb95-4ea8-4a2d-91ee-8a5f7b772a31", "ROLE-ADMIN-STAMP", "Admin", "ADMIN" },
                    { "e16ef7b4-6054-4a2f-87e3-0b8a3ac7f17d", "ROLE-USER-STAMP", "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "f91e7861-ef2b-4332-a0de-8ec0076be336", 0, "STATIC-CONCURRENCY-STAMP-ADMIN", "admin@waschool.local", true, false, null, "ADMIN@WASCHOOL.LOCAL", "ADMIN@WASCHOOL.LOCAL", "AQAAAAIAAYagAAAAEHmDaHEY8Vo10pVvR4c/5yYD98R1QKLubHmwdComY+FiRr8DeICgYzYQ9PEDyXOB+Q==", null, false, "STATIC-SECURITY-STAMP-ADMIN", false, "admin@waschool.local" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Description", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2315), "Stock control, forecasting, and replenishment.", "Inventory Management" },
                    { 2, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2319), "Daily warehouse workflows and KPI tracking.", "Warehouse Operations" },
                    { 3, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2320), "Supplier-to-customer flow and logistics planning.", "Supply Chain Basics" },
                    { 4, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2321), "Layout, slotting, and utilization efficiency.", "Storage Optimization" },
                    { 5, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2321), "Scanning technologies for product traceability.", "Barcode Systems" },
                    { 6, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2322), "Safety procedures and risk prevention in warehouses.", "Logistics Safety" }
                });

            migrationBuilder.InsertData(
                table: "Lessons",
                columns: new[] { "Id", "CreatedAt", "Description", "KeyConcepts", "RelatedWarehouseConcepts", "Summary", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2340), "Core roles of logistics in modern businesses.", "Inbound flow, outbound flow, distribution, lead time", "Dock operations, shipping schedule", "Logistics coordinates movement, storage, and delivery performance.", "Introduction to Logistics" },
                    { 2, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2345), "How goods move through receiving, storage, picking, and dispatch.", "Stock entry, stock rotation, replenishment", "FIFO, reorder point", "Understanding lifecycle stages improves availability and service level.", "Inventory Lifecycle" },
                    { 3, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2345), "Organizing zones and processes for speed and accuracy.", "Zone picking, aisle mapping, bin labels", "Put-away, order batching", "Clear organization reduces travel time and picking errors.", "Warehouse Organization" },
                    { 4, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2346), "Using scanning technologies to improve traceability.", "Barcode labels, RFID tags, scan events", "Item tracking, real-time updates", "Scanning systems reduce manual entry mistakes and improve visibility.", "Barcode and RFID Systems" },
                    { 5, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2347), "Comparing two common stock rotation methods.", "FIFO, LIFO, shelf life, valuation", "Perishable goods, turnover rate", "Method choice affects waste control and operational planning.", "FIFO and LIFO Methods" },
                    { 6, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2347), "Best practices for slotting and capacity usage.", "ABC analysis, cube utilization, fast movers", "Layout planning, location strategy", "Smart slotting shortens picking routes and improves throughput.", "Storage Optimization" },
                    { 7, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2348), "Essential safety standards for people and equipment.", "PPE, forklift lanes, hazard reporting", "Compliance, safety audits", "Consistent safety rules reduce incidents and downtime.", "Warehouse Safety Rules" },
                    { 8, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2349), "How suppliers, warehouses, and transport partners connect.", "Supplier reliability, lead time variability, service level", "Procurement planning, demand balancing", "Coordinated supply chain decisions stabilize inventory and delivery.", "Supply Chain Management" },
                    { 9, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2349), "Planning outbound operations and delivery priorities.", "Route planning, order consolidation, last-mile delivery", "Dispatch sequence, carrier selection", "Efficient distribution improves customer satisfaction and cost control.", "Product Distribution" },
                    { 10, new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2350), "Methods for continuous stock visibility and control.", "Cycle count, variance analysis, stock alerts", "Inventory accuracy, shrinkage prevention", "Frequent monitoring detects issues before they impact service.", "Stock Monitoring Techniques" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "3a9ecb95-4ea8-4a2d-91ee-8a5f7b772a31", "f91e7861-ef2b-4332-a0de-8ec0076be336" });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "CategoryId", "CorrectAnswer", "CreatedAt", "Difficulty", "OptionA", "OptionB", "OptionC", "OptionD", "Points", "Title" },
                values: new object[,]
                {
                    { 1, 1, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2367), "Easy", "First In First Out", "Fast Inventory Flow Operation", "Final Inventory Freight Order", "Freight Input Freight Output", 5, "What does FIFO mean in warehouse management?" },
                    { 2, 1, "B", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2371), "Easy", "Improve website speed", "Prevent stockouts", "Reduce barcode size", "Track truck fuel", 5, "What is safety stock mainly used for?" },
                    { 3, 1, "B", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2372), "Medium", "Warehouse paint color", "Lead time demand", "Number of printers", "Number of parking spots", 8, "Reorder point usually combines average demand with:" },
                    { 4, 1, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2373), "Medium", "Inventory accuracy", "Forklift speed", "Supplier contracts", "Office decoration", 8, "Cycle counting helps improve:" },
                    { 5, 1, "B", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2374), "Easy", "Too many items in storage", "No available stock for demand", "Wrong barcode format", "Late lunch break", 5, "A stockout means:" },
                    { 6, 2, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2375), "Easy", "Receiving goods", "Customer payment", "Invoice printing", "Vehicle wash", 5, "Put-away process starts after:" },
                    { 7, 2, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2414), "Medium", "Group similar orders", "Skip packaging", "Avoid scanning", "Delay dispatch", 8, "Wave picking is used to:" },
                    { 8, 2, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2415), "Easy", "Time from unloading to storage", "Time from order to payment", "Time from hiring to training", "Time from scan to print", 5, "Dock-to-stock time measures:" },
                    { 9, 2, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2416), "Medium", "Correctly picked order lines", "Email response time", "Dock light brightness", "Forklift battery brand", 8, "Order picking accuracy KPI tracks:" },
                    { 10, 2, "B", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2417), "Hard", "Increase long-term storage", "Move goods quickly through facility", "Eliminate labeling", "Increase manual entries", 10, "Cross-docking aims to:" },
                    { 11, 3, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2418), "Easy", "Suppliers", "Retail shelves", "Social media", "Warehouse gates", 5, "Supply chain starts with:" },
                    { 12, 3, "B", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2419), "Medium", "Stable planning", "Higher inventory uncertainty", "Lower demand", "Faster barcodes", 8, "Lead time variability often causes:" },
                    { 13, 3, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2420), "Easy", "Third-Party Logistics", "Three Product Lines", "Third Packing Level", "Transport Security Layer", 5, "3PL means:" },
                    { 14, 3, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2421), "Hard", "Percentage of demand met from stock", "Fuel usage rate", "Forklift speed score", "Storage humidity", 10, "Fill rate is:" },
                    { 15, 3, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2423), "Medium", "Demand exceeds available stock", "All shipments are early", "Safety stock is high", "Label printer stops", 8, "A backorder occurs when:" },
                    { 16, 4, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2424), "Medium", "Product placement efficiency", "Website forms", "Invoice design", "Gate color", 8, "Slotting optimization focuses on:" },
                    { 17, 4, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2425), "Medium", "Near dispatch zones", "In remote corners", "Outside warehouse", "On office desks", 8, "ABC slotting typically places high-movers:" },
                    { 18, 4, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2426), "Hard", "Using vertical and horizontal storage volume", "Truck tire pressure", "Packaging color", "Order status text", 10, "Cube utilization refers to:" },
                    { 19, 4, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2427), "Easy", "Lower shelves", "Top racks", "Office cabinets", "Near emergency exit", 5, "Best location for heavy products is usually:" },
                    { 20, 4, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2428), "Easy", "Picking speed and accuracy", "Internet bandwidth", "Power supply", "Air conditioning", 5, "A clear location code improves:" },
                    { 21, 5, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2429), "Easy", "Product tracking", "Web development", "Network security", "Color printing", 5, "Main purpose of barcode systems is:" },
                    { 22, 5, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2430), "Hard", "Be read without direct line of sight", "Store videos", "Replace forklifts", "Increase pallet weight", 10, "RFID differs from basic barcode because it can:" },
                    { 23, 5, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2431), "Medium", "Incorrect inventory records", "Faster dispatch", "Lower demand", "Better packing", 8, "A scanning error usually leads to:" },
                    { 24, 5, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2432), "Easy", "Receiving and picking", "Employee interviews", "Contract negotiation", "Truck refueling", 5, "Barcode labels are commonly used during:" },
                    { 25, 5, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2433), "Medium", "Track item movement instantly", "Modify payroll", "Design packaging", "Set office schedules", 8, "Real-time scan updates help managers:" },
                    { 26, 6, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2434), "Easy", "Personal Protective Equipment", "Product Placement Engine", "Process Planning Event", "Public Packaging Entry", 5, "PPE in warehouse safety refers to:" },
                    { 27, 6, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2435), "Medium", "Marked travel lanes and trained operators", "Faster music", "Open storage bins", "No warning signs", 8, "Forklift safety requires:" },
                    { 28, 6, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2436), "Medium", "Reported and analyzed", "Ignored", "Deleted from logs", "Shared only verbally", 8, "A near-miss should be:" },
                    { 29, 6, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2437), "Easy", "Product collapse and injuries", "Barcode scanning", "Order batching", "Route planning", 5, "Proper pallet stacking reduces risk of:" },
                    { 30, 6, "A", new DateTime(2026, 5, 13, 19, 51, 34, 983, DateTimeKind.Utc).AddTicks(2438), "Easy", "Clearly marked and always accessible", "Used for storage", "Locked during shifts", "Hidden from visitors", 5, "Emergency exits in warehouses should be:" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Questions_CategoryId",
                table: "Questions",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_TestQuestions_QuestionId",
                table: "TestQuestions",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_TestResults_StudentId",
                table: "TestResults",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TestResults_TestId",
                table: "TestResults",
                column: "TestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Lessons");

            migrationBuilder.DropTable(
                name: "TestQuestions");

            migrationBuilder.DropTable(
                name: "TestResults");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Tests");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
