
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();
app.UseMiddleware<MVC01Assignment.CustomMiddilewares.RequestTimingMiddleware>();

app.Use(async (context,next)=>

{
    //Request
    Console.WriteLine("HiFormRquest");
    await next.Invoke();
    Console.WriteLine("HiFormRespond");

});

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
    name: "shop",
    pattern: "shop/Product",
    defaults: new { controller = "Product", action = "GetProductById" }
    );

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
