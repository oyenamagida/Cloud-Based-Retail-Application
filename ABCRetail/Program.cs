using ABCRetail.Data;
using Azure.Storage.Blobs;
using ABCRetail.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Azure.Data.Tables;
using Azure.Storage.Queues;
using ABCRetail.Services;

namespace ABCRetail
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddSingleton(x => new BlobServiceClient(builder.Configuration["AzureStorage:ConnectionString"]));

            // Table service (for NoSQL-style storage)
            builder.Services.AddSingleton<TableServiceClient>(provider =>
                new TableServiceClient(
                    provider.GetRequiredService<IConfiguration>()["AzureStorage:ConnectionString"]
                )
            );

            // Queue service (for background task messaging)
            builder.Services.AddSingleton<QueueServiceClient>(provider =>
                new QueueServiceClient(
                    provider.GetRequiredService<IConfiguration>()["AzureStorage:ConnectionString"]
                )
            );

            // Custom services for handling blob and table operations
            builder.Services.AddSingleton<AzureBlobService>();
            builder.Services.AddSingleton<AzureTableService>();

            builder.Services.AddDistributedMemoryCache(); // stores session in memory
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30); // session timeout
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });


            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
           
            app.UseRouting();
            
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();


            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Catalogue}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapRazorPages(); 


            using (var scope = app.Services.CreateScope())
            {

                var roleAdm = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userAdm = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                string[] roles = new[] { "Admin", "Customer" };
                foreach (var r in roles)
                {

                    if (!await roleAdm.RoleExistsAsync(r))
                    { await roleAdm.CreateAsync(new IdentityRole(r)); }
                }
                var adminEmail = "Admin@abcRetail.com";
                var adminUser = await userAdm.FindByEmailAsync(adminEmail);

                if (adminUser == null)
                {

                    adminUser = new ApplicationUser
                    {

                        UserName = adminEmail,
                        Email = adminEmail,
                        FullName = "Stubbz Carter"

                    };
                    await userAdm.CreateAsync(adminUser, "Admin1!");
                    await userAdm.AddToRoleAsync(adminUser, "Admin");

                }

                
            }
            app.Run();
        }
    }
}
