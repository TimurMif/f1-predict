using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace F1Predict.Infrastructure.EfCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Constructors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Nationality = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Constructors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GrandPrix",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CircuitName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    RoundNumber = table.Column<int>(type: "integer", nullable: false),
                    Year = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrandPrix", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Seasons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Year = table.Column<int>(type: "integer", nullable: false),
                    IsCalendarComplete = table.Column<bool>(type: "boolean", nullable: false),
                    TitlesAwardedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seasons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nickname = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    VkId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    TelegramId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    Points = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Drivers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Number = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Nationality = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false),
                    ConstructorId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drivers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Drivers_Constructors_ConstructorId",
                        column: x => x.ConstructorId,
                        principalTable: "Constructors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    GrandPrixId = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    DateStart = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DateEnd = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sessions_GrandPrix_GrandPrixId",
                        column: x => x.GrandPrixId,
                        principalTable: "GrandPrix",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Titles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Year = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Titles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Titles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UsersChampionships",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Year = table.Column<int>(type: "integer", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "integer", nullable: false),
                    InviteCode = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersChampionships", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsersChampionships_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DriverResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SessionId = table.Column<int>(type: "integer", nullable: false),
                    DriverId = table.Column<int>(type: "integer", nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false),
                    BestLapTimeMs = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DriverResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DriverResults_Drivers_DriverId",
                        column: x => x.DriverId,
                        principalTable: "Drivers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DriverResults_Sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Predictions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    SessionId = table.Column<int>(type: "integer", nullable: false),
                    DriverTopOneId = table.Column<int>(type: "integer", nullable: false),
                    DriverTopTwoId = table.Column<int>(type: "integer", nullable: false),
                    DriverTopThreeId = table.Column<int>(type: "integer", nullable: false),
                    BestSessionLapTimeMs = table.Column<int>(type: "integer", nullable: true),
                    TotalPointsForThisPrediction = table.Column<int>(type: "integer", nullable: false),
                    Created = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Edited = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Predictions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Predictions_Drivers_DriverTopOneId",
                        column: x => x.DriverTopOneId,
                        principalTable: "Drivers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Predictions_Drivers_DriverTopThreeId",
                        column: x => x.DriverTopThreeId,
                        principalTable: "Drivers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Predictions_Drivers_DriverTopTwoId",
                        column: x => x.DriverTopTwoId,
                        principalTable: "Drivers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Predictions_Sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Predictions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserInChampionships",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ChampionshipId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    TotalPoints = table.Column<int>(type: "integer", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserInChampionships", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserInChampionships_UsersChampionships_ChampionshipId",
                        column: x => x.ChampionshipId,
                        principalTable: "UsersChampionships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserInChampionships_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Constructors",
                columns: new[] { "Id", "Name", "Nationality", "Points" },
                values: new object[,]
                {
                    { 1, "Red Bull", "Austria", 143 },
                    { 2, "Mercedes", "German", 151 },
                    { 3, "Ferrari", "Italy", 120 },
                    { 4, "McLaren", "Britain", 174 },
                    { 5, "Williams", "Britain", 56 },
                    { 6, "Haas", "USA", 23 },
                    { 7, "Racing Bulls", "Austria", 41 },
                    { 8, "Audi", "German", 11 },
                    { 9, "Alpine", "France", 19 },
                    { 10, "Aston Martin", "Britain", 9 },
                    { 11, "Cadillac", "USA", 0 }
                });

            migrationBuilder.InsertData(
                table: "GrandPrix",
                columns: new[] { "Id", "CircuitName", "Country", "Name", "RoundNumber", "Year" },
                values: new object[,]
                {
                    { 1, "Albert Park", "Australia", "Australian Grand Prix", 1, 2026 },
                    { 2, "Shanghai GP", "China", "Chinese Grand Prix", 2, 2026 },
                    { 3, "Suzuka", "Japan", "Japanese Grand Prix", 3, 2026 },
                    { 4, "Albert Park", "Australia", "Australian Grand Prix", 1, 2027 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Nickname", "Points", "TelegramId", "VkId" },
                values: new object[,]
                {
                    { 1, "Алексей", 82, null, "100001" },
                    { 2, "Мария", 47, null, "100002" },
                    { 3, "Дмитрий", 20, "tg_300003", null },
                    { 4, "Анна", 44, "tg_400004", null },
                    { 5, "Иван", 20, "tg_500005", "100005" }
                });

            migrationBuilder.InsertData(
                table: "Drivers",
                columns: new[] { "Id", "ConstructorId", "FirstName", "LastName", "Nationality", "Number", "Points" },
                values: new object[,]
                {
                    { 1, 2, "George", "Russell", "Britain", "63", 65 },
                    { 2, 2, "Kimi", "Antonelli", "Italy", "12", 86 },
                    { 3, 1, "Max", "Verstappen", "Netherlands", "3", 98 },
                    { 4, 1, "Isack", "Hadjar", "France", "6", 45 },
                    { 5, 4, "Lando", "Norris", "Britain", "1", 91 },
                    { 6, 4, "Oscar", "Piastri", "Australia", "81", 83 },
                    { 7, 3, "Charles", "Leclerc", "Monaco", "16", 68 },
                    { 8, 3, "Lewis", "Hamilton", "Britain", "44", 52 },
                    { 9, 5, "Alexander", "Albon", "Thailand", "23", 24 },
                    { 10, 5, "Carlos", "Sainz", "Spain", "55", 32 },
                    { 11, 7, "Liam", "Lawson", "New Zealand", "30", 22 },
                    { 12, 7, "Arvid", "Lindblad", "Britain", "41", 19 },
                    { 13, 6, "Esteban", "Ocon", "France", "31", 9 },
                    { 14, 6, "Oliver", "Bearman", "Britain", "87", 14 },
                    { 15, 8, "Nico", "Hulkenberg", "Germany", "27", 4 },
                    { 16, 8, "Gabriel", "Bortoleto", "Brazil", "5", 7 },
                    { 17, 9, "Pierre", "Gasly", "France", "10", 12 },
                    { 18, 9, "Franco", "Colapinto", "Argentina", "43", 7 },
                    { 19, 10, "Fernando", "Alonso", "Spain", "14", 6 },
                    { 20, 10, "Lance", "Stroll", "Canada", "18", 3 },
                    { 21, 11, "Sergio", "Perez", "Mexico", "11", 0 },
                    { 22, 11, "Valtteri", "Bottas", "Finland", "77", 0 }
                });

            migrationBuilder.InsertData(
                table: "Sessions",
                columns: new[] { "Id", "DateEnd", "DateStart", "GrandPrixId", "Name", "Status", "Type" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 7, 6, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 7, 5, 0, 0, 0, DateTimeKind.Utc), 1, "Qualifying", 2, 1 },
                    { 2, new DateTime(2026, 3, 8, 6, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 8, 4, 0, 0, 0, DateTimeKind.Utc), 1, "Race", 2, 2 },
                    { 3, new DateTime(2026, 3, 13, 8, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 13, 7, 30, 0, 0, DateTimeKind.Utc), 2, "Sprint Qualifying", 2, 4 },
                    { 4, new DateTime(2026, 3, 14, 4, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 14, 3, 0, 0, 0, DateTimeKind.Utc), 2, "Sprint", 2, 3 },
                    { 5, new DateTime(2026, 3, 14, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 14, 7, 0, 0, 0, DateTimeKind.Utc), 2, "Qualifying", 2, 1 },
                    { 6, new DateTime(2026, 3, 15, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 15, 7, 0, 0, 0, DateTimeKind.Utc), 2, "Race", 2, 2 },
                    { 7, new DateTime(2026, 3, 28, 7, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 28, 6, 0, 0, 0, DateTimeKind.Utc), 3, "Qualifying", 2, 1 },
                    { 8, new DateTime(2026, 3, 29, 7, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 29, 5, 0, 0, 0, DateTimeKind.Utc), 3, "Race", 2, 2 },
                    { 9, new DateTime(2027, 3, 6, 6, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 3, 6, 5, 0, 0, 0, DateTimeKind.Utc), 4, "Qualifying", 0, 1 },
                    { 10, new DateTime(2027, 3, 7, 6, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 3, 7, 4, 0, 0, 0, DateTimeKind.Utc), 4, "Race", 0, 2 }
                });

            migrationBuilder.InsertData(
                table: "Titles",
                columns: new[] { "Id", "UserId", "Year" },
                values: new object[,]
                {
                    { 1, 1, 2025 },
                    { 2, 1, 2023 },
                    { 3, 2, 2024 }
                });

            migrationBuilder.InsertData(
                table: "UsersChampionships",
                columns: new[] { "Id", "CreatedByUserId", "InviteCode", "Year" },
                values: new object[,]
                {
                    { 1, 1, "A1B2C3", 2026 },
                    { 2, 3, "X9Y8Z7", 2026 }
                });

            migrationBuilder.InsertData(
                table: "DriverResults",
                columns: new[] { "Id", "BestLapTimeMs", "DriverId", "Position", "SessionId" },
                values: new object[,]
                {
                    { 1, 75800, 1, 1, 1 },
                    { 2, 75934, 2, 2, 1 },
                    { 3, 76105, 5, 3, 1 },
                    { 4, 76240, 6, 4, 1 },
                    { 5, 76388, 7, 5, 1 },
                    { 6, 81212, 1, 1, 2 },
                    { 7, 80950, 7, 2, 2 },
                    { 8, 81340, 5, 3, 2 },
                    { 9, 81105, 8, 4, 2 },
                    { 10, 81020, 2, 5, 2 },
                    { 11, 92310, 5, 1, 3 },
                    { 12, 92455, 6, 2, 3 },
                    { 13, 92601, 1, 3, 3 },
                    { 14, 92780, 3, 4, 3 },
                    { 15, 92902, 8, 5, 3 },
                    { 16, 94100, 6, 1, 4 },
                    { 17, 94050, 5, 2, 4 },
                    { 18, 94320, 8, 3, 4 },
                    { 19, 94410, 1, 4, 4 },
                    { 20, 94555, 7, 5, 4 },
                    { 21, 91480, 2, 1, 5 },
                    { 22, 91533, 1, 2, 5 },
                    { 23, 91702, 5, 3, 5 },
                    { 24, 91890, 7, 4, 5 },
                    { 25, 91975, 3, 5, 5 },
                    { 26, 96020, 2, 1, 6 },
                    { 27, 95870, 5, 2, 6 },
                    { 28, 96150, 1, 3, 6 },
                    { 29, 96300, 6, 4, 6 },
                    { 30, 96410, 8, 5, 6 },
                    { 31, 88950, 3, 1, 7 },
                    { 32, 89010, 5, 2, 7 },
                    { 33, 89220, 6, 3, 7 },
                    { 34, 89340, 2, 4, 7 },
                    { 35, 89401, 1, 5, 7 },
                    { 36, 93100, 5, 1, 8 },
                    { 37, 93250, 6, 2, 8 },
                    { 38, 93420, 3, 3, 8 },
                    { 39, 93390, 1, 4, 8 },
                    { 40, 93640, 7, 5, 8 }
                });

            migrationBuilder.InsertData(
                table: "Predictions",
                columns: new[] { "Id", "BestSessionLapTimeMs", "Created", "DriverTopOneId", "DriverTopThreeId", "DriverTopTwoId", "Edited", "SessionId", "TotalPointsForThisPrediction", "UserId" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2026, 3, 7, 4, 0, 0, 0, DateTimeKind.Utc), 1, 5, 7, null, 2, 30, 1 },
                    { 2, null, new DateTime(2026, 3, 6, 22, 0, 0, 0, DateTimeKind.Utc), 1, 7, 5, null, 2, 12, 2 },
                    { 3, null, new DateTime(2026, 3, 7, 23, 0, 0, 0, DateTimeKind.Utc), 3, 6, 5, null, 2, 0, 3 },
                    { 4, 75800, new DateTime(2026, 3, 6, 3, 0, 0, 0, DateTimeKind.Utc), 1, 6, 2, null, 1, 22, 1 },
                    { 5, null, new DateTime(2026, 3, 12, 19, 30, 0, 0, DateTimeKind.Utc), 5, 1, 6, null, 3, 30, 4 },
                    { 6, 91500, new DateTime(2026, 3, 13, 13, 0, 0, 0, DateTimeKind.Utc), 2, 5, 1, null, 5, 35, 2 },
                    { 7, null, new DateTime(2026, 3, 14, 11, 0, 0, 0, DateTimeKind.Utc), 5, 1, 2, new DateTime(2026, 3, 15, 5, 0, 0, 0, DateTimeKind.Utc), 6, 14, 4 },
                    { 8, 88900, new DateTime(2026, 3, 27, 15, 0, 0, 0, DateTimeKind.Utc), 3, 2, 5, null, 7, 20, 3 },
                    { 9, null, new DateTime(2026, 3, 28, 19, 0, 0, 0, DateTimeKind.Utc), 5, 1, 6, null, 8, 20, 5 },
                    { 10, null, new DateTime(2026, 3, 28, 7, 0, 0, 0, DateTimeKind.Utc), 5, 3, 6, new DateTime(2026, 3, 29, 2, 0, 0, 0, DateTimeKind.Utc), 8, 30, 1 }
                });

            migrationBuilder.InsertData(
                table: "UserInChampionships",
                columns: new[] { "Id", "ChampionshipId", "JoinedAt", "TotalPoints", "UserId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 3, 1, 10, 0, 0, 0, DateTimeKind.Utc), 82, 1 },
                    { 2, 1, new DateTime(2026, 3, 2, 12, 0, 0, 0, DateTimeKind.Utc), 47, 2 },
                    { 3, 1, new DateTime(2026, 3, 3, 9, 0, 0, 0, DateTimeKind.Utc), 44, 4 },
                    { 4, 2, new DateTime(2026, 3, 1, 18, 0, 0, 0, DateTimeKind.Utc), 20, 3 },
                    { 5, 2, new DateTime(2026, 3, 4, 20, 0, 0, 0, DateTimeKind.Utc), 20, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_DriverResults_DriverId",
                table: "DriverResults",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_DriverResults_SessionId_DriverId",
                table: "DriverResults",
                columns: new[] { "SessionId", "DriverId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DriverResults_SessionId_Position",
                table: "DriverResults",
                columns: new[] { "SessionId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Drivers_ConstructorId",
                table: "Drivers",
                column: "ConstructorId");

            migrationBuilder.CreateIndex(
                name: "IX_Drivers_Number",
                table: "Drivers",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GrandPrix_Year_RoundNumber",
                table: "GrandPrix",
                columns: new[] { "Year", "RoundNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Predictions_DriverTopOneId",
                table: "Predictions",
                column: "DriverTopOneId");

            migrationBuilder.CreateIndex(
                name: "IX_Predictions_DriverTopThreeId",
                table: "Predictions",
                column: "DriverTopThreeId");

            migrationBuilder.CreateIndex(
                name: "IX_Predictions_DriverTopTwoId",
                table: "Predictions",
                column: "DriverTopTwoId");

            migrationBuilder.CreateIndex(
                name: "IX_Predictions_SessionId",
                table: "Predictions",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_Predictions_UserId_SessionId",
                table: "Predictions",
                columns: new[] { "UserId", "SessionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Seasons_Year",
                table: "Seasons",
                column: "Year",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_GrandPrixId",
                table: "Sessions",
                column: "GrandPrixId");

            migrationBuilder.CreateIndex(
                name: "IX_Titles_UserId_Year",
                table: "Titles",
                columns: new[] { "UserId", "Year" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserInChampionships_ChampionshipId",
                table: "UserInChampionships",
                column: "ChampionshipId");

            migrationBuilder.CreateIndex(
                name: "IX_UserInChampionships_UserId",
                table: "UserInChampionships",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_TelegramId",
                table: "Users",
                column: "TelegramId",
                unique: true,
                filter: "\"TelegramId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Users_VkId",
                table: "Users",
                column: "VkId",
                unique: true,
                filter: "\"VkId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UsersChampionships_CreatedByUserId",
                table: "UsersChampionships",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UsersChampionships_InviteCode",
                table: "UsersChampionships",
                column: "InviteCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DriverResults");

            migrationBuilder.DropTable(
                name: "Predictions");

            migrationBuilder.DropTable(
                name: "Seasons");

            migrationBuilder.DropTable(
                name: "Titles");

            migrationBuilder.DropTable(
                name: "UserInChampionships");

            migrationBuilder.DropTable(
                name: "Drivers");

            migrationBuilder.DropTable(
                name: "Sessions");

            migrationBuilder.DropTable(
                name: "UsersChampionships");

            migrationBuilder.DropTable(
                name: "Constructors");

            migrationBuilder.DropTable(
                name: "GrandPrix");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
