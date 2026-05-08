using Microsoft.EntityFrameworkCore;
using LoanManagementSystem.Models;

namespace LoanManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<LoanType> LoanTypes { get; set; }
        public DbSet<LoanApplication> LoanApplications { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<LoanApprovalWorkflow> LoanApprovalWorkflows { get; set; }
        public DbSet<LoanDisbursement> LoanDisbursements { get; set; }
        public DbSet<EMISchedule> EMISchedules { get; set; }
        public DbSet<NPATracking> NPATrackings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // User indexes
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // CNIC Number unique index
            modelBuilder.Entity<User>()
                .HasIndex(u => u.CNICNumber)
                .IsUnique()
                .HasDatabaseName("IX_Users_CNICNumber");

            // Phone number index for faster search
            modelBuilder.Entity<User>()
                .HasIndex(u => u.PhoneNumber)
                .HasDatabaseName("IX_Users_PhoneNumber");

            // User table configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.CNICNumber)
                    .HasColumnType("varchar(15)")
                    .HasMaxLength(15);

                entity.Property(e => e.PhoneNumber)
                    .HasColumnType("varchar(15)")
                    .HasMaxLength(15);

                entity.Property(e => e.Role)
                    .HasDefaultValue("Customer");

                entity.Property(e => e.CreditScore)
                    .HasDefaultValue(300);
            });


            modelBuilder.Entity<LoanType>()
                .HasIndex(lt => lt.LoanTypeName)
                .IsUnique();


            // LoanApplication relationships
            modelBuilder.Entity<LoanApplication>()
                .HasOne(la => la.User)
                .WithMany(u => u.LoanApplications)
                .HasForeignKey(la => la.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoanApplication>()
                .HasOne(la => la.LoanType)
                .WithMany(lt => lt.LoanApplications)
                .HasForeignKey(la => la.LoanTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Document relationships
            modelBuilder.Entity<Document>()
                .HasOne(d => d.LoanApplication)
                .WithMany(la => la.Documents)
                .HasForeignKey(d => d.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);

            // LoanApprovalWorkflow relationships
            modelBuilder.Entity<LoanApprovalWorkflow>()
                .HasOne(w => w.LoanApplication)
                .WithMany(la => la.ApprovalWorkflows)
                .HasForeignKey(w => w.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LoanApprovalWorkflow>()
                .HasOne(w => w.Verifier)
                .WithMany(u => u.Approvals)
                .HasForeignKey(w => w.VerifierId)
                .OnDelete(DeleteBehavior.Restrict);

            // LoanDisbursement relationship
            modelBuilder.Entity<LoanDisbursement>()
                .HasOne(ld => ld.LoanApplication)
                .WithOne(la => la.LoanDisbursement)
                .HasForeignKey<LoanDisbursement>(ld => ld.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);

            // EMISchedule relationships
            modelBuilder.Entity<EMISchedule>()
                .HasOne(e => e.LoanApplication)
                .WithMany(la => la.EMISchedules)
                .HasForeignKey(e => e.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);

            // NPATracking relationships
            modelBuilder.Entity<NPATracking>()
                .HasOne(n => n.LoanApplication)
                .WithMany()
                .HasForeignKey(n => n.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);


            // LoanApplication decimal precision
            modelBuilder.Entity<LoanApplication>()
                .Property(l => l.LoanAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<LoanApplication>()
                .Property(l => l.InterestRate)
                .HasPrecision(5, 2);

            // EMISchedule decimal precision
            modelBuilder.Entity<EMISchedule>()
                .Property(e => e.PrincipalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<EMISchedule>()
                .Property(e => e.InterestAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<EMISchedule>()
                .Property(e => e.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<EMISchedule>()
                .Property(e => e.PaidAmount)
                .HasPrecision(18, 2);

            // LoanDisbursement decimal precision
            modelBuilder.Entity<LoanDisbursement>()
                .Property(ld => ld.DisbursedAmount)
                .HasPrecision(18, 2);

            // NPATracking decimal precision
            modelBuilder.Entity<NPATracking>()
                .Property(n => n.OverdueAmount)
                .HasPrecision(18, 2);


            modelBuilder.Entity<LoanApplication>()
                .Property(l => l.ApplicationStatus)
                .HasDefaultValue("Pending");

            modelBuilder.Entity<LoanApplication>()
        .Property(l => l.ApplicationDate)
        .HasDefaultValueSql(null);

            modelBuilder.Entity<EMISchedule>()
                .Property(e => e.PaymentStatus)
                .HasDefaultValue("Pending");

            modelBuilder.Entity<NPATracking>()
                .Property(n => n.Status)
                .HasDefaultValue("Active");
        }
    }
}