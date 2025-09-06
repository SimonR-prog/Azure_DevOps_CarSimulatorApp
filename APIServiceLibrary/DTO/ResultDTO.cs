
namespace APIServiceLibrary.DTO;

public class ResultDTO
{
    public string Gender { get; set; } = null!;
    public NameDTO Name { get; set; } = null!;
    public LocationDTO Location { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Cell { get; set; } = null!;
}
