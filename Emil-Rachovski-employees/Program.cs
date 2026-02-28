using Emil_Rachovski_employees.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Register application services
builder.Services.AddScoped<ICsvParserService, CsvParserService>();
builder.Services.AddScoped<IEmployeePairAnalyzer, EmployeePairAnalyzer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Disabled HTTPS redirection for demo purposes
// app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
