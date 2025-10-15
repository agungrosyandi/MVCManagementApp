using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Plugin.Datastore.SQL;
using Plugin.Datastore.SQL.Database;
using Plugin.DataStore.InMemory;
using UseCases.Interface.category;
using UseCases.Interface.DataStorePluginInterface;
using UseCases.Interface.Products;
using UseCases.Interface.Transactions;
using UseCases.Services.Categories;
using UseCases.Services.Products;
using UseCases.Services.Transactions;

namespace MVCApp;

public static class DependencyInjection
{
    // add cors policy ---------------------

    public static WebApplicationBuilder AddCorsPolicy(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(
              opt => opt.AddPolicy("AllowAll",
              opt => opt.AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowAnyOrigin()
              )
        );

        return builder;
    }

    // add service integration supports ---------------------

    public static WebApplicationBuilder AddServiceIntegrationSupports(this WebApplicationBuilder builder)
    {
        builder.Services.AddRazorPages();
        builder.Services.AddControllersWithViews();

        return builder;
    }

    // add application service ---------------------

    public static WebApplicationBuilder AddApplicationServices(this WebApplicationBuilder builder)
    {
        //builder.Services.AddTransient<TokenProvider>();

        // category dependencies injection

        builder.Services.AddTransient<IViewCategories, ViewCategories>();
        builder.Services.AddTransient<IViewSelectedCategory, ViewSelectedCategory>();
        builder.Services.AddTransient<IEditCategory, EditCategory>();
        builder.Services.AddTransient<IAddCategory, AddCategory>();
        builder.Services.AddTransient<IDeleteCategory, DeleteCategory>();

        // product dependencies injection

        builder.Services.AddTransient<IAddProduct, AddProduct>();
        builder.Services.AddTransient<IDeleteProduct, DeleteProduct>();
        builder.Services.AddTransient<IEditProduct, EditProduct>();
        builder.Services.AddTransient<ISellProduct, SellProduct>();
        builder.Services.AddTransient<IViewProductsInCategory, ViewProductsInCategory>();
        builder.Services.AddTransient<IViewProducts, ViewProducts>();
        builder.Services.AddTransient<IViewSelectedProduct, ViewSelectedProduct>();

        // transactions dependencies injection

        builder.Services.AddTransient<IGetTodayTransactions, GetTodayTransactions>();
        builder.Services.AddTransient<IRecordTransaction, RecordTransaction>();
        builder.Services.AddTransient<ISearchTransactions, SearchTransactions>();

        return builder;
    }

    // ADD MEMORY REPOSITORY SERVICES ---------------------

    public static WebApplicationBuilder AddMemoryRepositoryServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<ICategoryRepository, CategoriesInMemoryRepository>();
        builder.Services.AddSingleton<IProductsRepository, ProductsInMemoryRepository>();
        builder.Services.AddSingleton<ITransactionRepository, TransactionsInMemoryRepository>();

        return builder;
    }

    // ADD SQL REPOSITORY SERVICES ---------------------

    public static WebApplicationBuilder AddSqlRepositoryServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddTransient<ICategoryRepository, CategorySqlRepository>();
        builder.Services.AddTransient<IProductsRepository, ProductsSqlRepository>();
        builder.Services.AddTransient<ITransactionRepository, TransactionSqlRepository>();

        return builder;
    }

    // observability ---------------------

    public static WebApplicationBuilder AddObservability(this WebApplicationBuilder builder)
    {
        builder.Services.AddOpenTelemetry()
                  .ConfigureResource(resources => resources.AddService(builder.Environment.ApplicationName))
                  .WithTracing(tracing => tracing
                      .AddHttpClientInstrumentation()
                      .AddAspNetCoreInstrumentation()
                      .AddNpgsql())
                  .WithMetrics(metrics => metrics
                      .AddHttpClientInstrumentation()
                      .AddAspNetCoreInstrumentation()
                      .AddRuntimeInstrumentation())
                  .UseOtlpExporter();

        builder.Logging.AddOpenTelemetry(options =>
        {
            options.IncludeScopes = true;
            options.IncludeFormattedMessage = true;
        });

        return builder;
    }

    // database ---------------------

    public static WebApplicationBuilder AddDatabase(this WebApplicationBuilder builder)
    {
        // add app migration to postgreSQL server

        builder.Services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(
                        builder.Configuration.GetConnectionString("MarketManagement"),
                        npgsqlOptions => npgsqlOptions
                            .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schema.Application))
                    .UseSnakeCaseNamingConvention();
        });

        // add identity app migration to postgreSQL server

        builder.Services.AddDbContext<AppIdentityDbContext>(options =>
        {
            options.UseNpgsql(
                        builder.Configuration.GetConnectionString("MarketManagement"),
                        npgsqlOptions => npgsqlOptions.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schema.Identity))
                     .UseSnakeCaseNamingConvention();
        });

        return builder;
    }

    // add authentic ---------------------

    public static WebApplicationBuilder AddAuthenticationServices(this WebApplicationBuilder builder)
    {
        builder.Services
              .AddIdentity<IdentityUser, IdentityRole>(options =>
              {
                  // Identity password/security settings

                  options.Password.RequireDigit = true;
                  options.Password.RequiredLength = 6;
                  options.Password.RequireNonAlphanumeric = false;
                  options.Password.RequireUppercase = true;
                  options.Password.RequireLowercase = true;

                  options.User.RequireUniqueEmail = true;
              })
              .AddEntityFrameworkStores<AppIdentityDbContext>()
              .AddDefaultTokenProviders();

        // Configure cookie authentication

        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.HttpOnly = true;                  // prevent JS access
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // HTTPS only
            options.Cookie.SameSite = SameSiteMode.Strict;   // CSRF protection
            options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
            options.SlidingExpiration = true;

            // redirect paths

            options.LoginPath = "/Account/Login";
            options.LogoutPath = "/Account/Logout";
            options.AccessDeniedPath = "/Account/AccessDenied";
        });

        return builder;
    }
}
