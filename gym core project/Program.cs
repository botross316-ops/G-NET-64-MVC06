
using gymmanagement.BLL;
using gymmanagement.BLL.Services.Classes;
using gymmanagement.BLL.Services.interfaces;
using gymmanagement.DAL.Date.DbcontextS;
using gymmanagement.DAL.Repository;
using gymmanagement.DAL.Repository.Class;
using gymmanagement.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;

public partial class Program
{
 public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();
        builder.Services.AddDbContext<Dbcontext_gym>(optoin=>
        {
            optoin.UseSqlServer( builder.Configuration.GetConnectionString("DefaultConnection"));
        });
        

        builder.Services.AddScoped(typeof(IGenericRepository<>), typeof( GenericRepository<>));

        builder.Services.AddScoped<MemberServices>();
        builder.Services.AddScoped<ITrainerServices, TrainerServices>();
        builder.Services.AddScoped<IMemberServices, MemberServices>();
        builder.Services.AddScoped<ISessionRepository,SessionRepository>();
        builder.Services.AddScoped<ISessionServices, SessionServices>();

        builder.Services.AddAutoMapper(x => x.AddProfile(new MappingProfile()));
        builder.Services.AddScoped<
     gymmanagement.DAL.Repository.Interface.IUnitOfWork,
     gymmanagement.DAL.Repository.Class.UnitOfWork>();


        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
};