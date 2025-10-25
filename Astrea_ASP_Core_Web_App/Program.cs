using Microsoft.OpenApi.Models; // OpenApiInfo

var builder = WebApplication.CreateBuilder(args);

// Add services.
builder.Services.AddControllersWithViews();

// Add Swagger services
builder.Services.AddEndpointsApiExplorer(); 
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Astrea ASP.NET Core Web App API",
        Version = "v1",
        Description = "Swagger surface to test JSON endpoints alongside MVC views."
    });

});

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();


}
else
{
    // Enable Swagger only in Development by default
    // Test in Swagger: localhost:{port}/swagger
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Astrea API v1"); //shows API endpoints now views
        c.RoutePrefix = "swagger"; // browse at /swagger
    });
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// I set this to None on project setup, don't think it does anything.
app.UseAuthorization();

// Conventional MVC routing (for Razor Views)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Attribute-routed API controllers 
app.MapControllers();

app.Run();
