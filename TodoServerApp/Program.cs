using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoServerApp.Components;
using TodoServerApp.Components.Account;
using TodoServerApp.Data;
using TodoServerApp.Data.Interfaces;
using TodoServerApp.Data.Services;
using System.Threading.Tasks;

namespace TodoServerApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddCascadingAuthenticationState();
            builder.Services.AddScoped<IdentityUserAccessor>();
            builder.Services.AddScoped<IdentityRedirectManager>();
            builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

            builder.Services.AddAuthentication(options =>
                {
                    options.DefaultScheme = IdentityConstants.ApplicationScheme;
                    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
                })
                .AddIdentityCookies();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

            builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();
            builder.Services.AddScoped<IDataService, MSSQLDataService>();

            var app = builder.Build();


            // Создание роли модератора и назначение её пользователю
            using (var scope = app.Services.CreateScope())
            {
                var serviceProvider = scope.ServiceProvider;

                var roleManager = serviceProvider
                    .GetRequiredService<RoleManager<IdentityRole>>();

                var userManager = serviceProvider
                    .GetRequiredService<UserManager<ApplicationUser>>();

                // Сначала создаём роль
                if (!await roleManager.RoleExistsAsync("Moderator"))
                {
                    var roleResult = await roleManager.CreateAsync(
                        new IdentityRole("Moderator"));

                    if (!roleResult.Succeeded)
                    {
                        throw new Exception(
                            "Не удалось создать роль Moderator: " +
                            string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                    }
                }

                // Затем находим пользователя и назначаем роль
                var moderatorEmail = app.Configuration["ModeratorEmail"];

                if (!string.IsNullOrWhiteSpace(moderatorEmail))
                {
                    var user = await userManager.FindByEmailAsync(moderatorEmail);

                    if (user != null &&
                        !await userManager.IsInRoleAsync(user, "Moderator"))
                    {
                        var result = await userManager.AddToRoleAsync(
                            user, "Moderator");

                        if (!result.Succeeded)
                        {
                            throw new Exception(
                                "Не удалось назначить роль модератора: " +
                                string.Join(", ", result.Errors.Select(e => e.Description)));
                        }
                    }
                }
            }


            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

                if (!db.Categories.Any())
                {
                    db.Categories.AddRange(
                        new Category { Name = "Программирование" },
                        new Category { Name = "C#" },
                        new Category { Name = "Blazor" },
                        new Category { Name = "Базы данных" },
                        new Category { Name = "Веб-разработка" },
                        new Category { Name = "Другое" }
                    );

                    db.SaveChanges();
                }
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            // Add additional endpoints required by the Identity /Account Razor components.
            app.MapAdditionalIdentityEndpoints();

            app.Run();
        }
    }
}
