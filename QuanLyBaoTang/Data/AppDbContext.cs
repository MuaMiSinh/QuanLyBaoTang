using Microsoft.EntityFrameworkCore;
using QuanLyBaoTang.Models;

namespace QuanLyBaoTang.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<Artifact> Artifacts => Set<Artifact>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Artifact>()
            .HasOne(a => a.Collection)
            .WithMany(c => c.Artifacts)
            .HasForeignKey(a => a.CollectionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Collection>().HasData(
            new Collection { CollectionId = 1, Name = "Đồ đồng Đông Sơn", Period = "Cổ đại", Origin = "Việt Nam" },
            new Collection { CollectionId = 2, Name = "Gốm sứ thời Lý - Trần", Period = "Trung đại", Origin = "Thăng Long" },
            new Collection { CollectionId = 3, Name = "Cổ vật Ai Cập", Period = "Cổ đại", Origin = "Ai Cập" }
        );

        modelBuilder.Entity<Artifact>().HasData(
            new Artifact { ArtifactId = 1, Name = "Trống đồng Ngọc Lũ", Age = 2500, Value = 5000000, CollectionId = 1 },
            new Artifact { ArtifactId = 2, Name = "Thạp đồng Đào Thịnh", Age = 2300, Value = 3200000, CollectionId = 1 },
            new Artifact { ArtifactId = 3, Name = "Rìu đồng gót vuông", Age = 2200, Value = 800000, CollectionId = 1 },
            new Artifact { ArtifactId = 4, Name = "Bình gốm hoa nâu", Age = 800, Value = 1500000, CollectionId = 2 },
            new Artifact { ArtifactId = 5, Name = "Đĩa sứ men ngọc", Age = 850, Value = 1200000, CollectionId = 2 },
            new Artifact { ArtifactId = 6, Name = "Ấm gốm men trắng", Age = 900, Value = 1800000, CollectionId = 2 },
            new Artifact { ArtifactId = 7, Name = "Tượng nhân sư đá", Age = 3200, Value = 9000000, CollectionId = 3 }
        );
    }
}
