using Microsoft.EntityFrameworkCore;
using static LobbyService;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

//Create in mem
builder.Services.AddDbContext<LobbyDb>(opt => opt.UseInMemoryDatabase("TodoList"));
builder.Services.AddOpenApi();

//builder.Services.AddScoped<LobbyDb>();
builder.Services.AddScoped<LobbyService>();

WebApplication app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var lobbyItems = app.MapGroup("/lobbies");

lobbyItems.MapPost("/", CreateLobby);
lobbyItems.MapDelete("/delete/{id}", DeleteLobby);
lobbyItems.MapGet("/all", GetLobbies);
lobbyItems.Map("/{id}", FindLobby);
lobbyItems.MapPost("/{id}/join", JoinLobby);
lobbyItems.MapPost("/{id}/leave", LeaveLobby);


static async Task<IResult> CreateLobby(CreateLobbyRequestDTO lobbyDTO, LobbyService lobbies)
{
    Lobby lobbyItem = await lobbies.CreateLobbyAsync(lobbyDTO);

    return TypedResults.Created($"/lobby/{lobbyItem.Id}");
}

static async Task<IResult> DeleteLobby(int id, LobbyService lobbies)
{
    bool result = await lobbies.DeleteLobbyAsync(id);
    return (result is true) ? TypedResults.Ok() : TypedResults.NotFound();
}

static async Task<IResult> GetLobbies(LobbyService lobbies)
{
    var result = await lobbies.GetLobbiesAsync();
    return TypedResults.Ok(result);
}

static async Task<IResult> FindLobby(int id, LobbyService lobbies)
{
    var result = await lobbies.GetLobbyAsync(id);

    if (result != null) return TypedResults.Ok(result);
    else return TypedResults.NotFound();
}

static async Task<IResult> JoinLobby(int id, PlayerCreationDTO player, LobbyService lobbies)
{
    var result = await lobbies.JoinLobbyAsync(id, player);

    return result switch
    {
        JoinResult.JoinedLobby => TypedResults.NoContent(),
        JoinResult.LobbyNotFound => TypedResults.NotFound("Lobby not found"),
        JoinResult.LobbyFull => TypedResults.Conflict("Server full"),
        JoinResult.NameTaken => TypedResults.Conflict("Server contains player with same name"),
        _ => TypedResults.StatusCode(500)
    };
}

static async Task<IResult> LeaveLobby(int id, PlayerCreationDTO player, LobbyService lobbies)
{
    var result = await lobbies.LeaveLobbyAsync(id, player);

    return result switch
    {
        LeaveResult.LobbyNotFound => TypedResults.NotFound("Lobby not found"),
        LeaveResult.PlayerNotFound => TypedResults.NotFound("Player not found"),
        LeaveResult.LeftLobby => TypedResults.NoContent(),
        _ => TypedResults.StatusCode(500)
    };
}

app.Run();