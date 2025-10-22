using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using RealEstate.Data;
using RealEstate.Models;

var builder = WebApplication.CreateBuilder(args);
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
var FrontendCorsPolicy = "AllowFrontend";
var SwaggerCorsPolicy = "_swaggerCorsPolicy";

// --- 1. SERVICE REGISTRATION ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Real Estate Management API", Version = "v1" });
});

// Configure MySQL DBContext with Pomelo provider
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<RealEstateContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString),
        mySqlOptions => mySqlOptions.EnableRetryOnFailure()
    )
);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    // This is the essential setting for breaking cycles
    options.JsonSerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.ReferenceHandler =
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

builder.Services.AddCors(options =>
{
    // 1. Policy for Swagger UI (Development/Internal Testing)
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins(
                "http://localhost:5191",
                "https://localhost:7049")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
    // 2. Policy for your Frontend Application (External)
    options.AddPolicy(name: FrontendCorsPolicy,
        policy =>
        {
            policy.WithOrigins("http://localhost:3001") // Your frontend URL
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

//// Configure MySQL DBContext with Pomelo provider
//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

//builder.Services.AddDbContext<RealEstateContext>(options =>
//    options.UseMySql(
//        connectionString,
//        ServerVersion.AutoDetect(connectionString),
//        mySqlOptions => mySqlOptions.EnableRetryOnFailure()
//    )
//);

var app = builder.Build();

// --- 2. PIPELINE CONFIGURATION ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Real Estate Management API V1");
    });
}

app.UseCors(MyAllowSpecificOrigins);
app.UseCors(SwaggerCorsPolicy);

// ----------------------------------------------------
//                        OWNERS
// ----------------------------------------------------

// POST /api/owners - Create
app.MapPost("/api/owners", async (RealEstateContext db, Owner owner) =>
{
    db.Owners.Add(owner);
    await db.SaveChangesAsync();
    return Results.Created($"/api/owners/{owner.OwnerId}", owner);
}).WithName("CreateOwner").WithOpenApi();

// GET /api/owners - Read All
app.MapGet("/api/owners", async (RealEstateContext db) =>
{
    return Results.Ok(await db.Owners.ToListAsync());
}).WithName("GetAllOwners").WithOpenApi();

// GET /api/owners/{id} - Read By Id
app.MapGet("/api/owners/{id}", async (int id, RealEstateContext db) =>
{
    return await db.Owners.FindAsync(id) is Owner owner ? Results.Ok(owner) : Results.NotFound();
}).WithName("GetOwnerById").WithOpenApi();

// PUT /api/owners/{id} - Update
app.MapPut("/api/owners/{id}", async (int id, Owner updatedOwner, RealEstateContext db) =>
{
    var owner = await db.Owners.FindAsync(id);
    if (owner is null) return Results.NotFound();

    owner.FirstName = updatedOwner.FirstName;
    owner.LastName = updatedOwner.LastName;
    owner.Email = updatedOwner.Email;
    owner.Phone = updatedOwner.Phone;

    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("UpdateOwner").WithOpenApi();

// DELETE /api/owners/{id} - Delete
app.MapDelete("/api/owners/{id}", async (int id, RealEstateContext db) =>
{
    var owner = await db.Owners.FindAsync(id);
    if (owner is null) return Results.NotFound();

    db.Owners.Remove(owner);
    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("DeleteOwner").WithOpenApi();

// ----------------------------------------------------
//                        TENANTS
// ----------------------------------------------------

// POST /api/tenants - Create
app.MapPost("/api/tenants", async (RealEstateContext db, Tenant tenant) =>
{
    db.Tenants.Add(tenant);
    await db.SaveChangesAsync();
    return Results.Created($"/api/tenants/{tenant.TenantId}", tenant);
}).WithName("CreateTenant").WithOpenApi();

// GET /api/tenants - Read All
app.MapGet("/api/tenants", async (RealEstateContext db) =>
{
    return Results.Ok(await db.Tenants.ToListAsync());
}).WithName("GetAllTenants").WithOpenApi();

// GET /api/tenants/{id} - Read By Id
app.MapGet("/api/tenants/{id}", async (int id, RealEstateContext db) =>
{
    return await db.Tenants.FindAsync(id) is Tenant tenant ? Results.Ok(tenant) : Results.NotFound();
}).WithName("GetTenantById").WithOpenApi();

// PUT /api/tenants/{id} - Update
app.MapPut("/api/tenants/{id}", async (int id, Tenant updatedTenant, RealEstateContext db) =>
{
    var tenant = await db.Tenants.FindAsync(id);
    if (tenant is null) return Results.NotFound();

    tenant.FirstName = updatedTenant.FirstName;
    tenant.LastName = updatedTenant.LastName;
    tenant.Email = updatedTenant.Email;
    tenant.Phone = updatedTenant.Phone;

    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("UpdateTenant").WithOpenApi();

// DELETE /api/tenants/{id} - Delete
app.MapDelete("/api/tenants/{id}", async (int id, RealEstateContext db) =>
{
    var tenant = await db.Tenants.FindAsync(id);
    if (tenant is null) return Results.NotFound();

    db.Tenants.Remove(tenant);
    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("DeleteTenant").WithOpenApi();

// ----------------------------------------------------
//                       PROPERTIES
// ----------------------------------------------------

// POST /api/properties - Create
app.MapPost("/api/properties", async (RealEstateContext db, Property property) =>
{
    db.Properties.Add(property);
    await db.SaveChangesAsync();
    return Results.Created($"/api/properties/{property.PropertyId}", property);
}).WithName("CreateProperty").WithOpenApi();

// GET /api/properties - Read All
app.MapGet("/api/properties", async (RealEstateContext db) =>
{
    return Results.Ok(await db.Properties.Include(p => p.Owner).ToListAsync());
}).WithName("GetAllProperties").WithOpenApi();

// GET /api/properties/{id} - Read By Id
app.MapGet("/api/properties/{id}", async (int id, RealEstateContext db) =>
{
    return await db.Properties.Include(p => p.Owner).FirstOrDefaultAsync(p => p.PropertyId == id)
        is Property property ? Results.Ok(property) : Results.NotFound();
}).WithName("GetPropertyById").WithOpenApi();

// PUT /api/properties/{id} - Update
app.MapPut("/api/properties/{id}", async (int id, Property updatedProperty, RealEstateContext db) =>
{
    var property = await db.Properties.FindAsync(id);
    if (property is null) return Results.NotFound();

    property.AddressLine1 = updatedProperty.AddressLine1;
    property.City = updatedProperty.City;
    property.PropertyType = updatedProperty.PropertyType;
    property.RentAmount = updatedProperty.RentAmount;
    property.Bedrooms = updatedProperty.Bedrooms;
    property.OwnerId = updatedProperty.OwnerId;

    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("UpdateProperty").WithOpenApi();

// DELETE /api/properties/{id} - Delete
app.MapDelete("/api/properties/{id}", async (int id, RealEstateContext db) =>
{
    var property = await db.Properties.FindAsync(id);
    if (property is null) return Results.NotFound();

    db.Properties.Remove(property);
    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("DeleteProperty").WithOpenApi();

// ----------------------------------------------------
//                        LEASES
// ----------------------------------------------------

// POST /api/leases - Create
app.MapPost("/api/leases", async (RealEstateContext db, Lease lease) =>
{
    db.Leases.Add(lease);
    await db.SaveChangesAsync();
    return Results.Created($"/api/leases/{lease.LeaseId}", lease);
}).WithName("CreateLease").WithOpenApi();

// GET /api/leases - Read All
app.MapGet("/api/leases", async (RealEstateContext db) =>
{
    return Results.Ok(await db.Leases.Include(l => l.Property).Include(l => l.Tenant).ToListAsync());
}).WithName("GetAllLeases").WithOpenApi();

// GET /api/leases/{id} - Read By Id
app.MapGet("/api/leases/{id}", async (int id, RealEstateContext db) =>
{
    return await db.Leases.Include(l => l.Property).Include(l => l.Tenant).FirstOrDefaultAsync(l => l.LeaseId == id)
        is Lease lease ? Results.Ok(lease) : Results.NotFound();
}).WithName("GetLeaseById").WithOpenApi();

// PUT /api/leases/{id} - Update
app.MapPut("/api/leases/{id}", async (int id, Lease updatedLease, RealEstateContext db) =>
{
    var lease = await db.Leases.FindAsync(id);
    if (lease is null) return Results.NotFound();

    lease.StartDate = updatedLease.StartDate;
    lease.EndDate = updatedLease.EndDate;
    lease.MonthlyRent = updatedLease.MonthlyRent;
    lease.Status = updatedLease.Status;
    lease.SecurityDeposit = updatedLease.SecurityDeposit;

    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("UpdateLease").WithOpenApi();

// DELETE /api/leases/{id} - Delete
app.MapDelete("/api/leases/{id}", async (int id, RealEstateContext db) =>
{
    var lease = await db.Leases.FindAsync(id);
    if (lease is null) return Results.NotFound();

    db.Leases.Remove(lease);
    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("DeleteLease").WithOpenApi();

// ----------------------------------------------------
//                       PAYMENTS
// ----------------------------------------------------

// POST /api/payments - Create
app.MapPost("/api/payments", async (RealEstateContext db, Payment payment) =>
{
    db.Payments.Add(payment);
    await db.SaveChangesAsync();
    return Results.Created($"/api/payments/{payment.PaymentId}", payment);
}).WithName("CreatePayment").WithOpenApi();

// GET /api/payments - Read All
app.MapGet("/api/payments", async (RealEstateContext db) =>
{
    return Results.Ok(await db.Payments.Include(p => p.Lease).ThenInclude(l => l.Tenant).ToListAsync());
}).WithName("GetAllPayments").WithOpenApi();

// GET /api/payments/{id} - Read By Id
app.MapGet("/api/payments/{id}", async (int id, RealEstateContext db) =>
{
    return await db.Payments.Include(p => p.Lease).FirstOrDefaultAsync(p => p.PaymentId == id)
        is Payment payment ? Results.Ok(payment) : Results.NotFound();
}).WithName("GetPaymentById").WithOpenApi();

// PUT /api/payments/{id} - Update
app.MapPut("/api/payments/{id}", async (int id, Payment updatedPayment, RealEstateContext db) =>
{
    var payment = await db.Payments.FindAsync(id);
    if (payment is null) return Results.NotFound();

    payment.Amount = updatedPayment.Amount;
    payment.PaymentMethod = updatedPayment.PaymentMethod;
    payment.Status = updatedPayment.Status;
    payment.Notes = updatedPayment.Notes;

    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("UpdatePayment").WithOpenApi();

// DELETE /api/payments/{id} - Delete
app.MapDelete("/api/payments/{id}", async (int id, RealEstateContext db) =>
{
    var payment = await db.Payments.FindAsync(id);
    if (payment is null) return Results.NotFound();

    db.Payments.Remove(payment);
    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("DeletePayment").WithOpenApi();

// ----------------------------------------------------
//                 MAINTENANCE REQUESTS
// ----------------------------------------------------

// POST /api/requests - Create
app.MapPost("/api/requests", async (RealEstateContext db, MaintenanceRequest request) =>
{
    db.MaintenanceRequests.Add(request);
    await db.SaveChangesAsync();
    return Results.Created($"/api/requests/{request.RequestId}", request);
}).WithName("CreateMaintenanceRequest").WithOpenApi();

// GET /api/requests - Read All
app.MapGet("/api/requests", async (RealEstateContext db) =>
{
    return Results.Ok(await db.MaintenanceRequests.Include(r => r.Property).ToListAsync());
}).WithName("GetAllMaintenanceRequests").WithOpenApi();

// GET /api/requests/{id} - Read By Id
app.MapGet("/api/requests/{id}", async (int id, RealEstateContext db) =>
{
    return await db.MaintenanceRequests.Include(r => r.Property).FirstOrDefaultAsync(r => r.RequestId == id)
        is MaintenanceRequest request ? Results.Ok(request) : Results.NotFound();
}).WithName("GetMaintenanceRequestById").WithOpenApi();

// PUT /api/requests/{id} - Update
app.MapPut("/api/requests/{id}", async (int id, MaintenanceRequest updatedRequest, RealEstateContext db) =>
{
    var request = await db.MaintenanceRequests.FindAsync(id);
    if (request is null) return Results.NotFound();

    request.Title = updatedRequest.Title;
    request.Description = updatedRequest.Description;
    request.Status = updatedRequest.Status;
    request.Priority = updatedRequest.Priority;
    request.ResolutionNotes = updatedRequest.ResolutionNotes;
    request.CompletionDate = updatedRequest.CompletionDate;

    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("UpdateMaintenanceRequest").WithOpenApi();

// DELETE /api/requests/{id} - Delete
app.MapDelete("/api/requests/{id}", async (int id, RealEstateContext db) =>
{
    var request = await db.MaintenanceRequests.FindAsync(id);
    if (request is null) return Results.NotFound();

    db.MaintenanceRequests.Remove(request);
    await db.SaveChangesAsync();
    return Results.NoContent();
}).WithName("DeleteMaintenanceRequest").WithOpenApi();

app.UseHttpsRedirection();

app.Run();
