using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

//Create in mem
builder.Services.AddDbContext<LobbyDb>(opt => opt.UseInMemoryDatabase("TodoList"));
builder.Services.AddOpenApi();

WebApplication app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var lobbyItems = app.MapGroup("/lobbies");

lobbyItems.MapPost("/", CreateLobby);
lobbyItems.MapGet("/all", GetLobbies);
lobbyItems.Map("/{id}", FindLobby);
lobbyItems.MapPost("/{id}/join", JoinLobby);
lobbyItems.MapPost("/{id}/leave", LeaveLobby);

static async Task<IResult> CreateLobby(CreateLobbyRequestDTO lobbyDTO, LobbyDb db)
{
    var lobbyItem = new Lobby
    {
        Name = lobbyDTO.Name,
        MaxPlayers = lobbyDTO.MaxPlayers,
        CurrentPlayers = 0,
        Creation = DateTime.UtcNow
    };

    db.Lobbies.Add(lobbyItem);
    await db.SaveChangesAsync();

    return TypedResults.Created($"/lobby/{lobbyItem.Id}");
}

static async Task<IResult> GetLobbies(LobbyDb db)
{
    return TypedResults.Ok(await db.Lobbies.Select(x => new GetLobbyResponseDTO(x)).ToArrayAsync());
}

static async Task<IResult> FindLobby(int id, LobbyDb db)
{
    return await db.Lobbies.FindAsync(id)
        is Lobby lobby
            ? TypedResults.Ok(new GetLobbyResponseDTO(lobby))
            : TypedResults.NotFound();
}

static async Task<IResult> JoinLobby(int id, PlayerCreationDTO newPlayer, LobbyDb db)
{
    var lobby = await db.Lobbies.Include(l => l.Players).FirstOrDefaultAsync(p => p.Id == id);

    if (lobby is null) return TypedResults.NotFound();
    if (lobby.MaxPlayers == lobby.CurrentPlayers) return TypedResults.Conflict("Server full");

    if (lobby.Players.Any(u => u.Name == newPlayer.Name)) return TypedResults.Conflict("Server contains player with same name");
    else lobby.Players.Add(newPlayer);

    lobby.CurrentPlayers += 1;

    await db.SaveChangesAsync();

    return TypedResults.NoContent();
}

static async Task<IResult> LeaveLobby(int id, PlayerCreationDTO player, LobbyDb db)
{
    var lobby = await db.Lobbies.Include(l => l.Players).FirstOrDefaultAsync(p => p.Id == id);

    if (lobby is null) return TypedResults.NotFound();

    PlayerCreationDTO? foundUser = lobby.Players.FirstOrDefault(u => u.Name == player.Name);
    if (foundUser != null) lobby.Players.Remove(foundUser);
    else return TypedResults.Conflict("Player not found");
    

    lobby.CurrentPlayers -= 1;

    await db.SaveChangesAsync();

    return TypedResults.NoContent();
}

app.Run();