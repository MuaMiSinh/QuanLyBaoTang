using System.ComponentModel.DataAnnotations;

namespace QuanLyBaoTang.Models;

public class Collection
{
    [Key]
    public int CollectionId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên bộ sưu tập"), StringLength(100)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập thời kỳ"), StringLength(100)]
    public string Period { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập nguồn gốc"), StringLength(100)]
    public string Origin { get; set; } = "";

    public List<Artifact> Artifacts { get; set; } = new();
}
