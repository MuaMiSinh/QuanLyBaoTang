namespace QuanLyBaoTang.Models;

public class CollectionArtifactViewModel
{
    public int ArtifactId { get; set; }
    public string ArtifactName { get; set; } = "";
    public int Age { get; set; }
    public decimal Value { get; set; }
    public int CollectionId { get; set; }
    public string CollectionName { get; set; } = "";
    public string Period { get; set; } = "";
    public string Origin { get; set; } = "";
}
