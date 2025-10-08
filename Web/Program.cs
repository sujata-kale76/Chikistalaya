using Infra;
using Infra.Repositories.Classes;
using Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(opt =>
{
    opt.IdleTimeout = TimeSpan.FromMinutes(20);
    opt.Cookie.IsEssential = true;
    opt.Cookie.HttpOnly = true;
});

builder.Services.AddControllersWithViews();
var scon = builder.Configuration.GetConnectionString("scon");
builder.Services.AddDbContextPool<ChikitsalayaContext>(
    opt=>opt.UseLazyLoadingProxies().UseSqlServer(scon));

builder.Services.AddScoped<IAdmin, AdminRepo>();
builder.Services.AddScoped<ICountry, CountryRepo>();
builder.Services.AddScoped<IState,StateRepo>();
builder.Services.AddScoped<ICity, CityRepo>();
builder.Services.AddScoped<ITax, TaxRepo>();

builder.Services.AddScoped<IChikitsalayaManager, ChikitsalayaManagerRepo>();
builder.Services.AddScoped<IChikitsalaya, chikitsalayaRepo>();
builder.Services.AddScoped<IBuilding, BuildingRepo>();
builder.Services.AddScoped<IFloor, FloorRepo>();
builder.Services.AddScoped<IRoomCategory,RoomCategoryRepo>();
builder.Services.AddScoped<IRoom, RoomRepo>();
builder.Services.AddScoped<IBed, BedRepo>();
builder.Services.AddScoped<IDoctor, DoctorRepo>();
builder.Services.AddScoped<IDoctorProfile,DoctorProfileRepo>();
builder.Services.AddScoped<ITreatment,TreatmentRepo>();
builder.Services.AddScoped<ITreatmentPackage, TreatmentPackageRepo>();
builder.Services.AddScoped<ITreatmentPackageDet, TreatmentPackageDetRepo>();
builder.Services.AddScoped<TreatmentPackageRepo>();
builder.Services.AddScoped<IUserCart, UserCartRepo>();
builder.Services.AddScoped<IPackageOrderPatient, PackageOrderPatientRepo>();
builder.Services.AddScoped<IPackageOrder, PackageOrderRepo>();
builder.Services.AddScoped<ITreatmentPhoto, TreatmentPhotosRepo>();
builder.Services.AddScoped<ITreatmentProcedure,TreatmentProcedureRepo>();
builder.Services.AddScoped<IAppointment, AppointmentRepo>();
builder.Services.AddScoped<ICasePaper,CasePaperRepo>();
builder.Services.AddScoped<IMedicine, MedicineRepo>();
builder.Services.AddScoped<IUser,UserRepo>();
builder.Services.AddScoped<IPackageOrderPayment, PackageOrderPaymentRepo>();
builder.Services.AddScoped<ICasePaperProcedure,CasePaperProcedureRepo>();
var app = builder.Build();
app.UseStaticFiles();
app.UseSession();
app.MapControllerRoute(
     name: "areas",
            pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
    );
app.MapDefaultControllerRoute();
app.Run();
