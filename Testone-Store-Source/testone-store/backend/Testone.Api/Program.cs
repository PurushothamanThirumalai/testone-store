using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Default")
    ?? builder.Configuration.GetConnectionString("Default")!;
var jwtKey = Environment.GetEnvironmentVariable("Jwt__Key")
    ?? builder.Configuration["Jwt:Key"]!;
builder.Services.AddDbContext<StoreDb>(o => o.UseSqlServer(connection));
builder.Services.AddCors(o => o.AddPolicy("frontend", p => p.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuer = true, ValidateAudience = true, ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"], ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});
builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseCors("frontend"); app.UseAuthentication(); app.UseAuthorization();

app.MapGet("/api/products", async (StoreDb db) =>
    await db.Products.Where(p => p.IsActive).Select(p => new ProductDto(p.Id,p.Name,p.Brand,p.Description,p.Price,p.ImageUrl,p.StockQuantity)).ToListAsync());

app.MapPost("/api/auth/register", async (RegisterRequest req, StoreDb db) =>
{
    if (string.IsNullOrWhiteSpace(req.FullName) || string.IsNullOrWhiteSpace(req.Email) || req.Password.Length < 8)
        return Results.BadRequest(new { message = "Enter your name, email and a password of at least 8 characters." });
    var email = req.Email.Trim().ToLowerInvariant();
    if (await db.Users.AnyAsync(u => u.Email == email)) return Results.Conflict(new { message = "Email already registered." });
    var user = new StoreUser { FullName=req.FullName.Trim(), Email=email, PasswordHash=BCrypt.Net.BCrypt.HashPassword(req.Password) };
    db.Users.Add(user); await db.SaveChangesAsync();
    return Results.Ok(new { token = MakeToken(user, builder.Configuration, jwtKey), user = new { user.Id, user.FullName, user.Email } });
});

app.MapPost("/api/auth/login", async (LoginRequest req, StoreDb db) =>
{
    var user = await db.Users.SingleOrDefaultAsync(u => u.Email == req.Email.Trim().ToLowerInvariant());
    if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
        return Results.Unauthorized();
    return Results.Ok(new { token = MakeToken(user, builder.Configuration, jwtKey), user = new { user.Id, user.FullName, user.Email } });
});

app.MapPost("/api/orders", async (CreateOrderRequest req, ClaimsPrincipal principal, StoreDb db) =>
{
    var userId = int.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
    if (req.Items.Count == 0 || req.Items.Any(i => i.Quantity < 1 || i.Quantity > 20))
        return Results.BadRequest(new { message = "Invalid cart." });
    await using var tx = await db.Database.BeginTransactionAsync();
    var ids = req.Items.Select(i => i.ProductId).Distinct().ToList();
    var products = await db.Products.Where(p => ids.Contains(p.Id) && p.IsActive).ToDictionaryAsync(p => p.Id);
    if (products.Count != ids.Count) return Results.BadRequest(new { message = "A product is unavailable." });
    decimal total = 0;
    foreach (var item in req.Items) {
        var p = products[item.ProductId];
        if (p.StockQuantity < item.Quantity) return Results.BadRequest(new { message = $"{p.Name} is out of stock." });
        total += p.Price * item.Quantity;
    }
    var order = new StoreOrder { UserId=userId, TotalAmount=total, Status="Pending" };
    db.Orders.Add(order); await db.SaveChangesAsync();
    foreach (var item in req.Items) {
        var p = products[item.ProductId]; p.StockQuantity -= item.Quantity;
        db.OrderItems.Add(new StoreOrderItem { OrderId=order.Id, ProductId=p.Id, ProductName=p.Name, UnitPrice=p.Price, Quantity=item.Quantity });
    }
    await db.SaveChangesAsync(); await tx.CommitAsync();
    return Results.Ok(new { orderId=order.Id, total=order.TotalAmount, status=order.Status, message="Order created. Payment is not yet captured." });
}).RequireAuthorization();

app.MapGet("/", () => "Testone API is running");
app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}");

static string MakeToken(StoreUser user, IConfiguration config, string key) {
    var claims = new[] { new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()), new Claim(ClaimTypes.Email,user.Email), new Claim(ClaimTypes.Name,user.FullName) };
    var token = new JwtSecurityToken(config["Jwt:Issuer"], config["Jwt:Audience"], claims,
        expires: DateTime.UtcNow.AddHours(8), signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256));
    return new JwtSecurityTokenHandler().WriteToken(token);
}
record ProductDto(int Id,string Name,string Brand,string? Description,decimal Price,string? ImageUrl,int StockQuantity);
record RegisterRequest(string FullName,string Email,string Password);
record LoginRequest(string Email,string Password);
record OrderItemRequest(int ProductId,int Quantity);
record CreateOrderRequest(List<OrderItemRequest> Items);

class StoreDb(DbContextOptions<StoreDb> options) : DbContext(options) {
    public DbSet<StoreUser> Users => Set<StoreUser>();
    public DbSet<StoreProduct> Products => Set<StoreProduct>();
    public DbSet<StoreOrder> Orders => Set<StoreOrder>();
    public DbSet<StoreOrderItem> OrderItems => Set<StoreOrderItem>();
}
class StoreUser { public int Id {get;set;} public string FullName {get;set;}=""; public string Email {get;set;}=""; public string PasswordHash {get;set;}=""; public DateTime CreatedAtUtc {get;set;} }
class StoreProduct { public int Id {get;set;} public string Name {get;set;}=""; public string Brand {get;set;}=""; public string? Description {get;set;} public decimal Price {get;set;} public string? ImageUrl {get;set;} public int StockQuantity {get;set;} public bool IsActive {get;set;} }
class StoreOrder { public int Id {get;set;} public int UserId {get;set;} public decimal TotalAmount {get;set;} public string Status {get;set;}="Pending"; public DateTime CreatedAtUtc {get;set;} }
class StoreOrderItem { public int Id {get;set;} public int OrderId {get;set;} public int ProductId {get;set;} public string ProductName {get;set;}=""; public decimal UnitPrice {get;set;} public int Quantity {get;set;} }
