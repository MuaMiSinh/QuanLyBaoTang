using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyBaoTang.Models;

public class Artifact
{
    [Key]
    public int ArtifactId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên hiện vật"), StringLength(100)]
    public string Name { get; set; } = "";

    [Required, Range(0, 100000, ErrorMessage = "Tuổi phải từ 0 đến 100000")]
    public int Age { get; set; }

    [Required, Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true, ErrorMessage = "Giá trị phải từ 0 đến 9999999999999999.99")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Value { get; set; }

    [Required, Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn bộ sưu tập")]
    [ForeignKey(nameof(Collection))]
    public int CollectionId { get; set; }

    public Collection? Collection { get; set; }
}
