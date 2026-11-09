public class GetLobbyResponseDTO
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int CurrentPlayers { get; set; }

    public GetLobbyResponseDTO() { }
    public GetLobbyResponseDTO(Lobby lobbyItem) =>
    (Id, Name, CurrentPlayers) = (lobbyItem.Id, lobbyItem.Name, lobbyItem.CurrentPlayers);
}
