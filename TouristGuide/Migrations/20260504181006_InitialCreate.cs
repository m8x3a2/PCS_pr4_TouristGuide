using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TouristGuide.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Region = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Population = table.Column<int>(type: "int", nullable: false),
                    History = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CoatOfArmsPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhotoPath = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Attractions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    History = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhotoPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WorkingHours = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TicketPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attractions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attractions_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "CoatOfArmsPath", "History", "Name", "PhotoPath", "Population", "Region" },
                values: new object[,]
                {
                    { 1, "/images/cities/moscow_coat.png", "Москва — столица России, один из крупнейших городов мира. Основана в 1147 году.", "Москва", "/images/cities/moscow.png", 12500000, "Московская область" },
                    { 2, "/images/cities/spb_coat.png", "Санкт-Петербург основан Петром I в 1703 году. Был столицей Российской империи.", "Санкт-Петербург", "/images/cities/spb.png", 5600000, "Ленинградская область" }
                });

            migrationBuilder.InsertData(
                table: "Attractions",
                columns: new[] { "Id", "CityId", "Description", "History", "Name", "PhotoPath", "TicketPrice", "WorkingHours" },
                values: new object[,]
                {
                    { 1, 1, "Главная площадь Москвы, объект всемирного наследия ЮНЕСКО.", "Красная площадь существует с конца XV века и является историческим центром Москвы.", "Красная площадь", "/images/attractions/red_square.png", null, "Открыта круглосуточно" },
                    { 2, 2, "Один из крупнейших художественных музеев мира.", "Эрмитаж основан в 1764 году Екатериной II как частная коллекция.", "Эрмитаж", "/images/attractions/hermitage.png", 600m, "Вт–Вс: 10:30–18:00, Ср: 10:30–21:00" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attractions_CityId",
                table: "Attractions",
                column: "CityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attractions");

            migrationBuilder.DropTable(
                name: "Cities");
        }
    }
}
