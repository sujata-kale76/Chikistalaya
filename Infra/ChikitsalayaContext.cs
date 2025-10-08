using Core;
using Microsoft.EntityFrameworkCore;

namespace Infra
{
    public class ChikitsalayaContext:DbContext
    {
        public ChikitsalayaContext(DbContextOptions<ChikitsalayaContext> opt):base (opt){}
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach(var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e=>e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }
            modelBuilder.Entity<TreatmentPackage>()
                .HasMany(p => p.TreatmentPackageDets)
                .WithOne(d => d.TreatmentPackage)
                .HasForeignKey(d => d.TreatmentPackageID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Doctor>().
                HasMany(p => p.DoctorProfiles)
                .WithOne(d => d.Doctor)
                .HasForeignKey(d => d.DoctorID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Admin>().HasData(
                new Admin()
                {
                    AdminID = 1,
                    FirstName = "Sujata",
                    LastName = "Kale",
                    EmailID = "sujatak7376@gmail.com",
                    Password = "7376",
                    MobileNo = "9021757376"
                    

                });
           
        }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Bed> Beds {  get; set; }
        public DbSet<Building> Buildings { get; set; }
        public DbSet<CasePaper> CasePapers { get; set; }
        public DbSet<CasePaperMedicine> CasePaperMedicines {  get; set; }
        public DbSet<CasePaperProcedure> CasePaperProcedures { get; set; }
        public DbSet<Chikitsalaya> Chikitsalayas { get; set; }
        public DbSet<ChikitsalayaManager> ChikitsalayaManagers { get; set; }
        public DbSet<City> Cities {  get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Doctor> Doctors {  get; set; }
        public DbSet<DoctorProfile> DoctorProfiles {  get; set; }
        public DbSet<Floor> Floors {  get; set; }
        public DbSet<Medicine> Medicines {  get; set; }
        public DbSet<PackageOrder> PackageOrders { get; set; }
        public DbSet<PackageOrderDet> PackageOrderDets {  get; set; }
        public DbSet<PackageOrderPatient> PackageOrderPatients { get; set; }
        public DbSet<Room> Rooms {  get; set; }
        public DbSet<RoomCategory> RoomCategories {  get; set; }
        public DbSet<State> States { get; set; } 
        public DbSet<Tax> Taxes {  get; set; }
        public DbSet<Treatment> Treatments { get; set; } 
        public DbSet<TreatmentPackage> TreatmentPackages { get; set; }
        public DbSet<TreatmentPackageDet> TreatmentPackageDets {  get; set; }
        public DbSet<TreatmentPhoto> TreatmentPhotos {  get; set; }
        public DbSet<TreatmentProcedure> TreatmentProcedures {  get; set; }
        public DbSet<User> Users {  get; set; }
        public DbSet<UserCart> UserCarts { get; set; }
        public DbSet<PackageOrderpayment> packageOrderpayments { get; set; }




    }
}
