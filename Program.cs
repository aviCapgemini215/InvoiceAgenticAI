using Microsoft.EntityFrameworkCore;
using InvoiceAgenticAI.Data;
using InvoiceAgenticAI.Agents;
using InvoiceAgenticAI.Services;

var builder = WebApplication.CreateBuilder(args);

// Register services first
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(
    o => o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<OcrService>();
builder.Services.AddScoped<InvoiceAiAgent>();
//builder.Services.AddSingleton<RetryAgent>();
builder.Services.AddScoped<ConfidenceAgent>();
builder.Services.AddScoped<HumanReviewAgent>();
builder.Services.AddSingleton<PdfTextService>();
builder.Services.AddSingleton<OpenAiInvoiceExtractor>();

var app = builder.Build();

// Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Invoice}/{action=Index}/{id?}");
app.Run();
