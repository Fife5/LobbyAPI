

using System.Runtime.CompilerServices;

//currently used as the creationDTO and as the actual obj
public class PlayerCreationDTO
{
    public int Id { get; set; }
    public required string Name { get; set; }
    

    public PlayerCreationDTO() {}
    public PlayerCreationDTO(PlayerCreationDTO player) => (Id, Name) = (player.Id, player.Name);


}