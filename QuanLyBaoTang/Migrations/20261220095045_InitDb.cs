using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuanLyBaoTang.Migrations
{
    /// <inheritdoc />
    public partial class InitDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Collections",
                columns: table => new
                {
                    CollectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Period = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Origin = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Collections", x => x.CollectionId);
                });

            migrationBuilder.CreateTable(
                name: "Artifacts",
                columns: table => new
                {
                    ArtifactId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CollectionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artifacts", x => x.ArtifactId);
                    table.ForeignKey(
                        name: "FK_Artifacts_Collections_CollectionId",
                        column: x => x.CollectionId,
                        principalTable: "Collections",
                        principalColumn: "CollectionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Collections",
                columns: new[] { "CollectionId", "Name", "Origin", "Period" },
                values: new object[,]
                {
                    { 1, "Đồ đồng Đông Sơn", "Việt Nam", "Cổ đại" },
                    { 2, "Gốm sứ thời Lý - Trần", "Thăng Long", "Trung đại" },
                    { 3, "Cổ vật Ai Cập", "Ai Cập", "Cổ đại" }
                });

            migrationBuilder.InsertData(
                table: "Artifacts",
                columns: new[] { "ArtifactId", "Age", "CollectionId", "Name", "Value" },
                values: new object[,]
                {
                    { 1, 2500, 1, "Trống đồng Ngọc Lũ", 5000000m },
                    { 2, 2300, 1, "Thạp đồng Đào Thịnh", 3200000m },
                    { 3, 2200, 1, "Rìu đồng gót vuông", 800000m },
                    { 4, 800, 2, "Bình gốm hoa nâu", 1500000m },
                    { 5, 850, 2, "Đĩa sứ men ngọc", 1200000m },
                    { 6, 900, 2, "Ấm gốm men trắng", 1800000m },
                    { 7, 3200, 3, "Tượng nhân sư đá", 9000000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Artifacts_CollectionId",
                table: "Artifacts",
                column: "CollectionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Artifacts");

            migrationBuilder.DropTable(
                name: "Collections");
        }
    }
}
