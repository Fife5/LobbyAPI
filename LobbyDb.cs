using Microsoft.EntityFrameworkCore;

public class LobbyDb : DbContext
{
    public LobbyDb(DbContextOptions<LobbyDb> options) : base(options) { }
    
    public DbSet<Lobby> Lobbies => Set<Lobby>();
}