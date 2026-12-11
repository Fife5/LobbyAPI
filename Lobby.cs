public class Lobby
{
	public int Id { get; set; }
    public int MaxPlayers { get; set; } = 4;
    public int CurrentPlayers => Players.Count;
    public required string Name { get; set; }
    public required DateTime Creation { get; set; }
    public List<PlayerCreationDTO> Players { get; set; } = new();
    

    public Lobby() { }

}

