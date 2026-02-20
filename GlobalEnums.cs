using System;

namespace shooterCourses
{
    // --- Course Types ---
    // Defines the different categories of courses offered by the range
    public enum CourseType
    {
        BasicPistol,
        AdvancedTactical,
        CompetencePreservation,
        Private,
        InstructorTraining
    }

    // --- Employee Roles ---
    // Defines the administrative and operational roles of workers
    public enum EmployeeRole
    {
        CEO,
        Secretary,
        Instructor,
        Salesperson
    }

    // Defines the professional ranking of instructors
    public enum InstructorRank
    {
        Senior,
        Regular,
        Reserve
    }

    // --- Course Statuses ---
    // Tracks the lifecycle of a course from planning to completion
    public enum CourseStatus
    {
        Planned,
        OpenForRegistration,
        Full,
        Active,
        Completed,
        Cancelled
    }

    // Tracks individual student presence in specific lessons
    public enum AttendanceStatus
    {
        Present,
        Absent,
        Late,
        Excused
    }

    // --- Payment & Registration ---
    // Defines the current state of a customer's payment for a course
    public enum PaymentStatus
    {
        Pending,
        Paid,
        Refunded,
        Failed,
        Cancelled
    }

    // Lists the available ways for customers to settle their balance
    public enum PaymentMethod
    {
        CreditCard,
        Cash,
        Bit,
        Check,
        BankTransfer,
        None
    }

    // --- Customer & Leads ---
    // Tracks the sales funnel progress for potential customers
    public enum LeadStatus
    {
        New,
        InTreatment,
        Cold,
        Converted,
        NotRelevant
    }

    // --- Range & Weapon Management ---
    // Tracks the physical state and availability of inventory weapons
    public enum WeaponStatus
    {
        Available,
        Rented,
        InMaintenance,
        Sold,
        Retired
    }

    // Physical geographical locations of the shooting ranges
    public enum RangeLocation
    {
        Herzliya,
        Azrikam
    }

    // --- Alerts (Retention Management) ---
    // Categorizes different types of customer retention notifications
    public enum AlertType
    {
        LicenseExpiry,
        DormantCustomer,
        HealthDeclarationExpiry
    }

    // Tracks whether a generated alert has been processed or sent
    public enum AlertStatus
    {
        Generated,
        Sent,
        Failed,
        Read
    }
}