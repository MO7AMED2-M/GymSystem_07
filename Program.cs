using GymSystem_01;
using GymSystem_01.Context;
using GymSystem_01.DataSeeding;
using GymSystem_01.Profiles;
using GymSystem_01.Repositories.Classes;
using GymSystem_01.Repositories.Interfaces;
using GymSystem_01.Services.Classes;
using GymSystem_01.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();
        builder.Services.AddDbContext<GymDbContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
        });

        builder.Services.AddScoped<IPlanRepository, PlanRepository>();
        builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
        builder.Services.AddScoped<IMemberRepository, MemberRepository>();
        builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
        builder.Services.AddScoped<ISessionRepository, SessionRepository>();

        builder.Services.AddScoped<IPlanService, PlanService>();
        builder.Services.AddScoped<IMemberService, MemberService>();
        builder.Services.AddScoped<ITrainerService, TrainerService>();
        builder.Services.AddScoped<IMembershipService, MembershipService>();
        builder.Services.AddScoped<IAttachmentService, AttachmentService>();
        builder.Services.AddScoped<ISessionService, SessionService>();
        builder.Services.AddScoped<IAnalyticalService, AnalyticalService>();
        builder.Services.AddAutoMapper(o =>
        {
            o.AddProfile(new MappingProfile());
        });
        builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        var app = builder.Build();

        await app.MigrateSeed();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthorization();

        app.MapStaticAssets();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();


        app.Run();
    }
}