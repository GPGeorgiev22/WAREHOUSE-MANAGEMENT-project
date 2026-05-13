using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WAschool.Models;

namespace WAschool.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Test> Tests => Set<Test>();
    public DbSet<TestQuestion> TestQuestions => Set<TestQuestion>();
    public DbSet<TestResult> TestResults => Set<TestResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TestQuestion>()
            .HasKey(tq => new { tq.TestId, tq.QuestionId });

        modelBuilder.Entity<TestQuestion>()
            .HasOne(tq => tq.Test)
            .WithMany(t => t.TestQuestions)
            .HasForeignKey(tq => tq.TestId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TestQuestion>()
            .HasOne(tq => tq.Question)
            .WithMany(q => q.TestQuestions)
            .HasForeignKey(tq => tq.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var adminRoleId = "3a9ecb95-4ea8-4a2d-91ee-8a5f7b772a31";
        var userRoleId = "e16ef7b4-6054-4a2f-87e3-0b8a3ac7f17d";
        var adminUserId = "f91e7861-ef2b-4332-a0de-8ec0076be336";

        var hasher = new PasswordHasher<IdentityUser>();
        var adminUser = new IdentityUser
        {
            Id = adminUserId,
            UserName = "admin@waschool.local",
            NormalizedUserName = "ADMIN@WASCHOOL.LOCAL",
            Email = "admin@waschool.local",
            NormalizedEmail = "ADMIN@WASCHOOL.LOCAL",
            EmailConfirmed = true,
            SecurityStamp = "STATIC-SECURITY-STAMP-ADMIN",
            ConcurrencyStamp = "STATIC-CONCURRENCY-STAMP-ADMIN"
        };
        adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin123!");

        modelBuilder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Id = adminRoleId,
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = "ROLE-ADMIN-STAMP"
            },
            new IdentityRole
            {
                Id = userRoleId,
                Name = "User",
                NormalizedName = "USER",
                ConcurrencyStamp = "ROLE-USER-STAMP"
            }
        );

        modelBuilder.Entity<IdentityUser>().HasData(adminUser);

        modelBuilder.Entity<IdentityUserRole<string>>().HasData(
            new IdentityUserRole<string> { UserId = adminUserId, RoleId = adminRoleId }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Inventory Management", Description = "Stock control, forecasting, and replenishment." },
            new Category { Id = 2, Name = "Warehouse Operations", Description = "Daily warehouse workflows and KPI tracking." },
            new Category { Id = 3, Name = "Supply Chain Basics", Description = "Supplier-to-customer flow and logistics planning." },
            new Category { Id = 4, Name = "Storage Optimization", Description = "Layout, slotting, and utilization efficiency." },
            new Category { Id = 5, Name = "Barcode Systems", Description = "Scanning technologies for product traceability." },
            new Category { Id = 6, Name = "Logistics Safety", Description = "Safety procedures and risk prevention in warehouses." }
        );

        modelBuilder.Entity<Lesson>().HasData(
            new Lesson { Id = 1, Title = "Introduction to Logistics", Description = "Core roles of logistics in modern businesses.", KeyConcepts = "Inbound flow, outbound flow, distribution, lead time", Summary = "Logistics coordinates movement, storage, and delivery performance.", RelatedWarehouseConcepts = "Dock operations, shipping schedule" },
            new Lesson { Id = 2, Title = "Inventory Lifecycle", Description = "How goods move through receiving, storage, picking, and dispatch.", KeyConcepts = "Stock entry, stock rotation, replenishment", Summary = "Understanding lifecycle stages improves availability and service level.", RelatedWarehouseConcepts = "FIFO, reorder point" },
            new Lesson { Id = 3, Title = "Warehouse Organization", Description = "Organizing zones and processes for speed and accuracy.", KeyConcepts = "Zone picking, aisle mapping, bin labels", Summary = "Clear organization reduces travel time and picking errors.", RelatedWarehouseConcepts = "Put-away, order batching" },
            new Lesson { Id = 4, Title = "Barcode and RFID Systems", Description = "Using scanning technologies to improve traceability.", KeyConcepts = "Barcode labels, RFID tags, scan events", Summary = "Scanning systems reduce manual entry mistakes and improve visibility.", RelatedWarehouseConcepts = "Item tracking, real-time updates" },
            new Lesson { Id = 5, Title = "FIFO and LIFO Methods", Description = "Comparing two common stock rotation methods.", KeyConcepts = "FIFO, LIFO, shelf life, valuation", Summary = "Method choice affects waste control and operational planning.", RelatedWarehouseConcepts = "Perishable goods, turnover rate" },
            new Lesson { Id = 6, Title = "Storage Optimization", Description = "Best practices for slotting and capacity usage.", KeyConcepts = "ABC analysis, cube utilization, fast movers", Summary = "Smart slotting shortens picking routes and improves throughput.", RelatedWarehouseConcepts = "Layout planning, location strategy" },
            new Lesson { Id = 7, Title = "Warehouse Safety Rules", Description = "Essential safety standards for people and equipment.", KeyConcepts = "PPE, forklift lanes, hazard reporting", Summary = "Consistent safety rules reduce incidents and downtime.", RelatedWarehouseConcepts = "Compliance, safety audits" },
            new Lesson { Id = 8, Title = "Supply Chain Management", Description = "How suppliers, warehouses, and transport partners connect.", KeyConcepts = "Supplier reliability, lead time variability, service level", Summary = "Coordinated supply chain decisions stabilize inventory and delivery.", RelatedWarehouseConcepts = "Procurement planning, demand balancing" },
            new Lesson { Id = 9, Title = "Product Distribution", Description = "Planning outbound operations and delivery priorities.", KeyConcepts = "Route planning, order consolidation, last-mile delivery", Summary = "Efficient distribution improves customer satisfaction and cost control.", RelatedWarehouseConcepts = "Dispatch sequence, carrier selection" },
            new Lesson { Id = 10, Title = "Stock Monitoring Techniques", Description = "Methods for continuous stock visibility and control.", KeyConcepts = "Cycle count, variance analysis, stock alerts", Summary = "Frequent monitoring detects issues before they impact service.", RelatedWarehouseConcepts = "Inventory accuracy, shrinkage prevention" }
        );

        modelBuilder.Entity<Question>().HasData(
            new Question { Id = 1, Title = "What does FIFO mean in warehouse management?", OptionA = "First In First Out", OptionB = "Fast Inventory Flow Operation", OptionC = "Final Inventory Freight Order", OptionD = "Freight Input Freight Output", CorrectAnswer = "A", Difficulty = DifficultyLevels.Easy, Points = 5, CategoryId = 1 },
            new Question { Id = 2, Title = "What is safety stock mainly used for?", OptionA = "Improve website speed", OptionB = "Prevent stockouts", OptionC = "Reduce barcode size", OptionD = "Track truck fuel", CorrectAnswer = "B", Difficulty = DifficultyLevels.Easy, Points = 5, CategoryId = 1 },
            new Question { Id = 3, Title = "Reorder point usually combines average demand with:", OptionA = "Warehouse paint color", OptionB = "Lead time demand", OptionC = "Number of printers", OptionD = "Number of parking spots", CorrectAnswer = "B", Difficulty = DifficultyLevels.Medium, Points = 8, CategoryId = 1 },
            new Question { Id = 4, Title = "Cycle counting helps improve:", OptionA = "Inventory accuracy", OptionB = "Forklift speed", OptionC = "Supplier contracts", OptionD = "Office decoration", CorrectAnswer = "A", Difficulty = DifficultyLevels.Medium, Points = 8, CategoryId = 1 },
            new Question { Id = 5, Title = "A stockout means:", OptionA = "Too many items in storage", OptionB = "No available stock for demand", OptionC = "Wrong barcode format", OptionD = "Late lunch break", CorrectAnswer = "B", Difficulty = DifficultyLevels.Easy, Points = 5, CategoryId = 1 },
            new Question { Id = 6, Title = "Put-away process starts after:", OptionA = "Receiving goods", OptionB = "Customer payment", OptionC = "Invoice printing", OptionD = "Vehicle wash", CorrectAnswer = "A", Difficulty = DifficultyLevels.Easy, Points = 5, CategoryId = 2 },
            new Question { Id = 7, Title = "Wave picking is used to:", OptionA = "Group similar orders", OptionB = "Skip packaging", OptionC = "Avoid scanning", OptionD = "Delay dispatch", CorrectAnswer = "A", Difficulty = DifficultyLevels.Medium, Points = 8, CategoryId = 2 },
            new Question { Id = 8, Title = "Dock-to-stock time measures:", OptionA = "Time from unloading to storage", OptionB = "Time from order to payment", OptionC = "Time from hiring to training", OptionD = "Time from scan to print", CorrectAnswer = "A", Difficulty = DifficultyLevels.Easy, Points = 5, CategoryId = 2 },
            new Question { Id = 9, Title = "Order picking accuracy KPI tracks:", OptionA = "Correctly picked order lines", OptionB = "Email response time", OptionC = "Dock light brightness", OptionD = "Forklift battery brand", CorrectAnswer = "A", Difficulty = DifficultyLevels.Medium, Points = 8, CategoryId = 2 },
            new Question { Id = 10, Title = "Cross-docking aims to:", OptionA = "Increase long-term storage", OptionB = "Move goods quickly through facility", OptionC = "Eliminate labeling", OptionD = "Increase manual entries", CorrectAnswer = "B", Difficulty = DifficultyLevels.Hard, Points = 10, CategoryId = 2 },
            new Question { Id = 11, Title = "Supply chain starts with:", OptionA = "Suppliers", OptionB = "Retail shelves", OptionC = "Social media", OptionD = "Warehouse gates", CorrectAnswer = "A", Difficulty = DifficultyLevels.Easy, Points = 5, CategoryId = 3 },
            new Question { Id = 12, Title = "Lead time variability often causes:", OptionA = "Stable planning", OptionB = "Higher inventory uncertainty", OptionC = "Lower demand", OptionD = "Faster barcodes", CorrectAnswer = "B", Difficulty = DifficultyLevels.Medium, Points = 8, CategoryId = 3 },
            new Question { Id = 13, Title = "3PL means:", OptionA = "Third-Party Logistics", OptionB = "Three Product Lines", OptionC = "Third Packing Level", OptionD = "Transport Security Layer", CorrectAnswer = "A", Difficulty = DifficultyLevels.Easy, Points = 5, CategoryId = 3 },
            new Question { Id = 14, Title = "Fill rate is:", OptionA = "Percentage of demand met from stock", OptionB = "Fuel usage rate", OptionC = "Forklift speed score", OptionD = "Storage humidity", CorrectAnswer = "A", Difficulty = DifficultyLevels.Hard, Points = 10, CategoryId = 3 },
            new Question { Id = 15, Title = "A backorder occurs when:", OptionA = "Demand exceeds available stock", OptionB = "All shipments are early", OptionC = "Safety stock is high", OptionD = "Label printer stops", CorrectAnswer = "A", Difficulty = DifficultyLevels.Medium, Points = 8, CategoryId = 3 },
            new Question { Id = 16, Title = "Slotting optimization focuses on:", OptionA = "Product placement efficiency", OptionB = "Website forms", OptionC = "Invoice design", OptionD = "Gate color", CorrectAnswer = "A", Difficulty = DifficultyLevels.Medium, Points = 8, CategoryId = 4 },
            new Question { Id = 17, Title = "ABC slotting typically places high-movers:", OptionA = "Near dispatch zones", OptionB = "In remote corners", OptionC = "Outside warehouse", OptionD = "On office desks", CorrectAnswer = "A", Difficulty = DifficultyLevels.Medium, Points = 8, CategoryId = 4 },
            new Question { Id = 18, Title = "Cube utilization refers to:", OptionA = "Using vertical and horizontal storage volume", OptionB = "Truck tire pressure", OptionC = "Packaging color", OptionD = "Order status text", CorrectAnswer = "A", Difficulty = DifficultyLevels.Hard, Points = 10, CategoryId = 4 },
            new Question { Id = 19, Title = "Best location for heavy products is usually:", OptionA = "Lower shelves", OptionB = "Top racks", OptionC = "Office cabinets", OptionD = "Near emergency exit", CorrectAnswer = "A", Difficulty = DifficultyLevels.Easy, Points = 5, CategoryId = 4 },
            new Question { Id = 20, Title = "A clear location code improves:", OptionA = "Picking speed and accuracy", OptionB = "Internet bandwidth", OptionC = "Power supply", OptionD = "Air conditioning", CorrectAnswer = "A", Difficulty = DifficultyLevels.Easy, Points = 5, CategoryId = 4 },
            new Question { Id = 21, Title = "Main purpose of barcode systems is:", OptionA = "Product tracking", OptionB = "Web development", OptionC = "Network security", OptionD = "Color printing", CorrectAnswer = "A", Difficulty = DifficultyLevels.Easy, Points = 5, CategoryId = 5 },
            new Question { Id = 22, Title = "RFID differs from basic barcode because it can:", OptionA = "Be read without direct line of sight", OptionB = "Store videos", OptionC = "Replace forklifts", OptionD = "Increase pallet weight", CorrectAnswer = "A", Difficulty = DifficultyLevels.Hard, Points = 10, CategoryId = 5 },
            new Question { Id = 23, Title = "A scanning error usually leads to:", OptionA = "Incorrect inventory records", OptionB = "Faster dispatch", OptionC = "Lower demand", OptionD = "Better packing", CorrectAnswer = "A", Difficulty = DifficultyLevels.Medium, Points = 8, CategoryId = 5 },
            new Question { Id = 24, Title = "Barcode labels are commonly used during:", OptionA = "Receiving and picking", OptionB = "Employee interviews", OptionC = "Contract negotiation", OptionD = "Truck refueling", CorrectAnswer = "A", Difficulty = DifficultyLevels.Easy, Points = 5, CategoryId = 5 },
            new Question { Id = 25, Title = "Real-time scan updates help managers:", OptionA = "Track item movement instantly", OptionB = "Modify payroll", OptionC = "Design packaging", OptionD = "Set office schedules", CorrectAnswer = "A", Difficulty = DifficultyLevels.Medium, Points = 8, CategoryId = 5 },
            new Question { Id = 26, Title = "PPE in warehouse safety refers to:", OptionA = "Personal Protective Equipment", OptionB = "Product Placement Engine", OptionC = "Process Planning Event", OptionD = "Public Packaging Entry", CorrectAnswer = "A", Difficulty = DifficultyLevels.Easy, Points = 5, CategoryId = 6 },
            new Question { Id = 27, Title = "Forklift safety requires:", OptionA = "Marked travel lanes and trained operators", OptionB = "Faster music", OptionC = "Open storage bins", OptionD = "No warning signs", CorrectAnswer = "A", Difficulty = DifficultyLevels.Medium, Points = 8, CategoryId = 6 },
            new Question { Id = 28, Title = "A near-miss should be:", OptionA = "Reported and analyzed", OptionB = "Ignored", OptionC = "Deleted from logs", OptionD = "Shared only verbally", CorrectAnswer = "A", Difficulty = DifficultyLevels.Medium, Points = 8, CategoryId = 6 },
            new Question { Id = 29, Title = "Proper pallet stacking reduces risk of:", OptionA = "Product collapse and injuries", OptionB = "Barcode scanning", OptionC = "Order batching", OptionD = "Route planning", CorrectAnswer = "A", Difficulty = DifficultyLevels.Easy, Points = 5, CategoryId = 6 },
            new Question { Id = 30, Title = "Emergency exits in warehouses should be:", OptionA = "Clearly marked and always accessible", OptionB = "Used for storage", OptionC = "Locked during shifts", OptionD = "Hidden from visitors", CorrectAnswer = "A", Difficulty = DifficultyLevels.Easy, Points = 5, CategoryId = 6 }
        );
    }
}
