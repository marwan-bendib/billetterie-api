using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors();
builder.Services.AddDbContext<AppDb>(o => o.UseSqlite("Data Source=donnees/participants.db"));
var app = builder.Build();
app.UseCors(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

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
// PUT : modifier le participant qui a cet Id
app.MapPut("/participants/{id}", async (int id, Participant modif, AppDb db) =>
{
    var p = await db.Participants.FindAsync(id);   // on retrouve le bon
    if (p is null) return Results.NotFound();       // il n'existe pas → 404

    p.Nom = modif.Nom;                              // on met à jour ses champs
    p.Email = modif.Email;
    await db.SaveChangesAsync();                     // on enregistre dans la base
    return Results.Ok(p);
});

// DELETE : supprimer le participant qui a cet Id
app.MapDelete("/participants/{id}", async (int id, AppDb db) =>
{
    var p = await db.Participants.FindAsync(id);
    if (p is null) return Results.NotFound();

    db.Participants.Remove(p);
    await db.SaveChangesAsync();
    return Results.Ok();
});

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