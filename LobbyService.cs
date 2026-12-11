using Microsoft.EntityFrameworkCore;

public class LobbyService
{
	private readonly LobbyDb _db;

	public LobbyService(LobbyDb db)
	{
		_db = db;
	}

	public async Task<Lobby> CreateLobbyAsync(CreateLobbyRequestDTO lobbyDTO)
	{
        var lobbyItem = new Lobby
        {
            Name = lobbyDTO.Name,
            MaxPlayers = lobbyDTO.MaxPlayers,
            Creation = DateTime.UtcNow
        };

        _db.Lobbies.Add(lobbyItem);

        await _db.SaveChangesAsync();

        return lobbyItem;
    }

    public async Task<bool> DeleteLobbyAsync(int id)
    {
        var lobby = await _db.Lobbies
            .Include(x => x.Players)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (lobby is Lobby)
        {
            _db.Remove(lobby);
            await _db.SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<GetLobbyResponseDTO[]> GetLobbiesAsync()
    {
        var lobbies = (await _db.Lobbies.Include(x => x.Players).ToListAsync())
            .Select(x => new GetLobbyResponseDTO(x))
            .ToArray();

        return lobbies;
    }

    public async Task<GetLobbyResponseDTO?> GetLobbyAsync(int id)
    {
        var lobby = await _db.Lobbies
            .Include(x => x.Players)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (lobby is Lobby)
        {
            return new GetLobbyResponseDTO(lobby);
        }
        else
        {
            return null;
        }
    }

    public enum JoinResult
    {
        LobbyNotFound,
        LobbyFull,
        NameTaken,
        JoinedLobby
    }

    public async Task<JoinResult> JoinLobbyAsync(int id, PlayerCreationDTO player)
    {
        var lobby = await _db.Lobbies.Include(l => l.Players).FirstOrDefaultAsync(p => p.Id == id);

        if (lobby is null) return JoinResult.LobbyNotFound;
        if (lobby.MaxPlayers == lobby.CurrentPlayers) return JoinResult.LobbyFull;

        if (lobby.Players.Any(u => u.Name == player.Name)) return JoinResult.NameTaken;

        else lobby.Players.Add(player);

        await _db.SaveChangesAsync();

        return JoinResult.JoinedLobby;
    }

    public enum LeaveResult
    {
        LobbyNotFound,
        PlayerNotFound,
        LeftLobby
    }

    public async Task<LeaveResult> LeaveLobbyAsync(int id, PlayerCreationDTO player)
    {
        var lobby = await _db.Lobbies.Include(l => l.Players).FirstOrDefaultAsync(p => p.Id == id);

        if (lobby is null) return LeaveResult.LobbyNotFound;

        PlayerCreationDTO? foundUser = lobby.Players.FirstOrDefault(u => u.Name == player.Name);

        if (foundUser != null) lobby.Players.Remove(foundUser);
        else return LeaveResult.PlayerNotFound;

        await _db.SaveChangesAsync();

        return LeaveResult.LeftLobby;
    }
}
