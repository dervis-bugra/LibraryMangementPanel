using FluentValidation;
using FluentValidation.AspNetCore;
using Library.BusinessLayer.Abstract;
using Library.BusinessLayer.Concrete;
using Library.DataAccsessLayer.Abstarct;
using Library.DataAccsessLayer.Context;
using Library.DataAccsessLayer.EntityFramework;
using Library.EntityLayer.Identity;
using Library.WebApi.Mapping;
using Library.WebApi.Middlewares;
using Library.WebApi.Services;
using Library.WebApi.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Writers;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<IdentityContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<AppUser, AppRole>()
    .AddEntityFrameworkStores<IdentityContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddScoped<TokenService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());


builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IBookDal, EfBookDal>();
builder.Services.AddScoped<IBookService, BookManager>();

builder.Services.AddScoped<IAnnouncementDal, EfAnnouncementDal>();
builder.Services.AddScoped<IAnnouncementService, AnnouncementManager>();

builder.Services.AddScoped<ICategoryDal, EfCategoryDal>();
builder.Services.AddScoped<ICategoryService, CategoryManager>();

builder.Services.AddScoped<IMemberDal, EfMemberDal>();
builder.Services.AddScoped<IMemberService, MemberManager>();

builder.Services.AddScoped<INewsletterSubscriberDal, EfNewsletterSubscriberDal>();
builder.Services.AddScoped<INewsletterSubscriberService, NewsletterSubscriberManager>();

builder.Services.AddScoped<IBorrowDal, EfBorrowDal>();
builder.Services.AddScoped<IBorrowService, BorrowManager>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddValidatorsFromAssemblyContaining<BookAddDtoValidator>();
builder.Services.AddFluentValidationAutoValidation();

builder.Host.UseSerilog((context, configuration) =>
configuration
.WriteTo.Console().WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
);

var app = builder.Build();

if (app.Configuration["Database:MigrateOnStartup"] == "true")
{
    using var scope = app.Services.CreateScope();

    var libraryContext = scope.ServiceProvider.GetRequiredService<LibraryContext>();
    libraryContext.Database.Migrate();

    var identityContext = scope.ServiceProvider.GetRequiredService<IdentityContext>();
    identityContext.Database.Migrate();
}
app.UseExceptionHandler();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Library API v1"));
}


app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

