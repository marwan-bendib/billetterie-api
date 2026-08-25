using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDb>(o => o.UseSqlite("Data Source=participants.db"));
var app = builder.Build();

// crée le fichier de base au premier démarrage
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDb>().Database.EnsureCreated();

app.MapPost("/participants", async (Participant p, AppDb db) =>
{
    db.Participants.Add(p);      // au lieu de liste.Add(p)
    await db.SaveChangesAsync(); // ← on écrit dans le fichier, pour de bon
    return p;
});

app.MapGet("/liste", async (AppDb db) => await db.Participants.ToListAsync());

app.Run();

class AppDb : DbContext
{
    public AppDb(DbContextOptions<AppDb> options) : base(options) { }
    public DbSet<Participant> Participants => Set<Participant>();
}

class Participant
{
    public int Id { get; set; }          // la base a besoin d'un Id pour chaque ligne
    public string Nom { get; set; } = "";
    public string Email { get; set; } = "";
}