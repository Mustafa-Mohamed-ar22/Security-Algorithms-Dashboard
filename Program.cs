var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<SecurityAlgorithmsDashboard.Services.CaesarService>();
builder.Services.AddScoped<SecurityAlgorithmsDashboard.Services.VernamService>();
builder.Services.AddScoped<SecurityAlgorithmsDashboard.Services.VigenereService>();
builder.Services.AddScoped<SecurityAlgorithmsDashboard.Services.RailFenceService>();
builder.Services.AddScoped<SecurityAlgorithmsDashboard.Services.AffineService>();
builder.Services.AddScoped<SecurityAlgorithmsDashboard.Services.HillService>();
builder.Services.AddScoped<SecurityAlgorithmsDashboard.Services.RsaService>();
builder.Services.AddScoped<SecurityAlgorithmsDashboard.Services.RowTranspositionService>();
builder.Services.AddScoped<SecurityAlgorithmsDashboard.Services.PlayfairService>();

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
