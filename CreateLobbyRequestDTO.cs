public class CreateLobbyRequestDTO
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int MaxPlayers { get; set; } = 4;

}
