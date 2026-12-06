using EquipmentBorrowing.Models;

namespace EquipmentBorrowing.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext db)
    {
        if (db.Categories.Any() || db.Equipment.Any() || db.Borrowers.Any() || db.BorrowRecords.Any())
            return;

        var today = DateTime.Today;

        var av = new Category { Name = "Audio/Visual", Description = "Projectors, microphones and presentation gear." };
        var cs = new Category { Name = "Computing", Description = "Laptops, tablets and related accessories." };
        var lab = new Category { Name = "Laboratory", Description = "Science laboratory instruments and equipment." };
        var sp = new Category { Name = "Sports", Description = "Sports balls, nets and recreational gear." };
        var fur = new Category { Name = "Furniture", Description = "Chairs, tables, whiteboards and room furniture." };
        db.Categories.AddRange(av, cs, lab, sp, fur);

        var equipment = new List<Equipment>
        {
            new() { Name = "Epson Projector EB-X06", AssetTag = "AV-001", Category = av, Description = "3600 lumens XGA projector with remote.", Condition = EquipmentCondition.Good, Status = EquipmentStatus.Available, DateAcquired = today.AddMonths(-18) },
            new() { Name = "Shure Wireless Microphone", AssetTag = "AV-002", Category = av, Description = "Handheld UHF microphone with receiver.", Condition = EquipmentCondition.Good, Status = EquipmentStatus.Borrowed, DateAcquired = today.AddMonths(-12) },
            new() { Name = "Document Camera Elmo", AssetTag = "AV-003", Category = av, Description = "Visualizer for live document display.", Condition = EquipmentCondition.Fair, Status = EquipmentStatus.Available, DateAcquired = today.AddMonths(-24) },
            new() { Name = "Dell Latitude 5420 Laptop", AssetTag = "CS-001", Category = cs, Description = "14-inch laptop with charger and sleeve.", Condition = EquipmentCondition.Good, Status = EquipmentStatus.Available, DateAcquired = today.AddMonths(-10) },
            new() { Name = "HP EliteBook 840 Laptop", AssetTag = "CS-002", Category = cs, Description = "14-inch laptop with charger.", Condition = EquipmentCondition.Good, Status = EquipmentStatus.Borrowed, DateAcquired = today.AddMonths(-8) },
            new() { Name = "iPad 10th Gen Tablet", AssetTag = "CS-003", Category = cs, Description = "Tablet with keyboard folio case.", Condition = EquipmentCondition.Good, Status = EquipmentStatus.Available, DateAcquired = today.AddMonths(-6) },
            new() { Name = "Compound Microscope", AssetTag = "LAB-001", Category = lab, Description = "400x binocular microscope.", Condition = EquipmentCondition.Good, Status = EquipmentStatus.Available, DateAcquired = today.AddMonths(-30) },
            new() { Name = "Oscilloscope Rigol DS1054Z", AssetTag = "LAB-002", Category = lab, Description = "4-channel 50MHz digital oscilloscope.", Condition = EquipmentCondition.Fair, Status = EquipmentStatus.Borrowed, DateAcquired = today.AddMonths(-20) },
            new() { Name = "Laboratory Hot Plate", AssetTag = "LAB-003", Category = lab, Description = "Ceramic hot plate with magnetic stirrer.", Condition = EquipmentCondition.Good, Status = EquipmentStatus.Available, DateAcquired = today.AddMonths(-15) },
            new() { Name = "Volleyball Set", AssetTag = "SP-001", Category = sp, Description = "Ball, net and boundary markers.", Condition = EquipmentCondition.Damaged, Status = EquipmentStatus.UnderMaintenance, DateAcquired = today.AddMonths(-24) },
            new() { Name = "Molten Basketball", AssetTag = "SP-002", Category = sp, Description = "Size 7 indoor/outdoor basketball.", Condition = EquipmentCondition.Good, Status = EquipmentStatus.Available, DateAcquired = today.AddMonths(-9) },
            new() { Name = "Badminton Racket Set", AssetTag = "SP-003", Category = sp, Description = "Four rackets with shuttlecocks and net.", Condition = EquipmentCondition.Fair, Status = EquipmentStatus.Available, DateAcquired = today.AddMonths(-14) },
            new() { Name = "Folding Chair", AssetTag = "FUR-001", Category = fur, Description = "Stackable plastic folding chair.", Condition = EquipmentCondition.Good, Status = EquipmentStatus.Available, DateAcquired = today.AddMonths(-36) },
            new() { Name = "Magnetic Whiteboard 180cm", AssetTag = "FUR-002", Category = fur, Description = "Wall-mount whiteboard with marker tray.", Condition = EquipmentCondition.Good, Status = EquipmentStatus.Borrowed, DateAcquired = today.AddMonths(-22) },
            new() { Name = "Study Table 2-Seater", AssetTag = "FUR-003", Category = fur, Description = "Wooden study table for two students.", Condition = EquipmentCondition.Fair, Status = EquipmentStatus.Available, DateAcquired = today.AddMonths(-40) },
        };
        db.Equipment.AddRange(equipment);

        var borrowers = new List<Borrower>
        {
            new() { FullName = "Maria Santos", IdNumber = "2021-10452", BorrowerType = BorrowerType.Student, Email = "msantos@university.edu", ContactNumber = "09171234567", Department = "Computer Science" },
            new() { FullName = "John Dela Cruz", IdNumber = "2022-11890", BorrowerType = BorrowerType.Student, Email = "jdelacruz@university.edu", ContactNumber = "09181234567", Department = "Electronics Engineering" },
            new() { FullName = "Dr. Ana Reyes", IdNumber = "F-00231", BorrowerType = BorrowerType.Faculty, Email = "areyes@university.edu", ContactNumber = "09191234567", Department = "Biology" },
            new() { FullName = "Prof. Luis Tan", IdNumber = "F-00187", BorrowerType = BorrowerType.Faculty, Email = "ltan@university.edu", Department = "Physical Education" },
            new() { FullName = "Grace Villanueva", IdNumber = "2023-10021", BorrowerType = BorrowerType.Student, Email = "gvillanueva@university.edu", ContactNumber = "09201234567", Department = "Physics" },
            new() { FullName = "Mark Lim", IdNumber = "2021-10999", BorrowerType = BorrowerType.Student, Email = "mlim@university.edu", ContactNumber = "09211234567", Department = "Physics" },
            new() { FullName = "Karen Bautista", IdNumber = "S-00455", BorrowerType = BorrowerType.Staff, Email = "kbautista@university.edu", ContactNumber = "09221234567", Department = "Library Services" },
            new() { FullName = "Jose Ramos", IdNumber = "S-00312", BorrowerType = BorrowerType.Staff, Email = "jramos@university.edu", ContactNumber = "09231234567", Department = "Maintenance" },
        };
        db.Borrowers.AddRange(borrowers);

        var eq = equipment.ToDictionary(e => e.AssetTag);
        var br = borrowers.ToDictionary(b => b.IdNumber);

        var records = new List<BorrowRecord>
        {
            // 4 returned
            new() { Equipment = eq["CS-001"], Borrower = br["2021-10452"], DateBorrowed = today.AddDays(-20), DueDate = today.AddDays(-10), DateReturned = today.AddDays(-11), ConditionOnReturn = EquipmentCondition.Good, Remarks = "Returned in good shape." },
            new() { Equipment = eq["AV-001"], Borrower = br["2022-11890"], DateBorrowed = today.AddDays(-15), DueDate = today.AddDays(-5), DateReturned = today.AddDays(-6), ConditionOnReturn = EquipmentCondition.Fair, Remarks = "Lamp slightly dim." },
            new() { Equipment = eq["LAB-001"], Borrower = br["F-00231"], DateBorrowed = today.AddDays(-30), DueDate = today.AddDays(-20), DateReturned = today.AddDays(-18), ConditionOnReturn = EquipmentCondition.Good },
            new() { Equipment = eq["SP-001"], Borrower = br["F-00187"], DateBorrowed = today.AddDays(-12), DueDate = today.AddDays(-2), DateReturned = today.AddDays(-1), ConditionOnReturn = EquipmentCondition.Damaged, Remarks = "Net torn during use." },
            // 2 active, on time
            new() { Equipment = eq["CS-002"], Borrower = br["2021-10452"], DateBorrowed = today.AddDays(-3), DueDate = today.AddDays(4) },
            new() { Equipment = eq["AV-002"], Borrower = br["2023-10021"], DateBorrowed = today.AddDays(-1), DueDate = today.AddDays(6) },
            // 2 active, overdue
            new() { Equipment = eq["LAB-002"], Borrower = br["2021-10999"], DateBorrowed = today.AddDays(-25), DueDate = today.AddDays(-7) },
            new() { Equipment = eq["FUR-002"], Borrower = br["S-00455"], DateBorrowed = today.AddDays(-30), DueDate = today.AddDays(-3) },
        };
        db.BorrowRecords.AddRange(records);

        db.SaveChanges();
    }
}
