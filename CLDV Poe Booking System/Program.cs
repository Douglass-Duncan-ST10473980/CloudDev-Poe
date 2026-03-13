using CLDV_Poe_Booking_System.Data;
using CLDV_Poe_Booking_System.Data.Interfaces;
using CLDV_Poe_Booking_System.Data.Sql;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Build the model 
builder.Services.AddScoped<SqlConnectionFactory>();


//Inject The Services 
//  -IVenuesSql -> VenuesSql
builder.Services.AddScoped<IVenuesSql, VenuesSql>();

//  -IEventsSql -> EventsSql
builder.Services.AddScoped<IEventsSql, EventsSql>();

//  -IBookingsSql -> BookingsSql
builder.Services.AddScoped<IBookingsSql, BookingsSql>();

//  -ICustomersql -> Customersql
builder.Services.AddScoped<ICustomerSql, CustomersSql>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Customers}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();