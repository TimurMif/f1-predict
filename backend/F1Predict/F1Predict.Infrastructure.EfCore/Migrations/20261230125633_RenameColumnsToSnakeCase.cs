using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace F1Predict.Infrastructure.EfCore.Migrations
{
    /// <inheritdoc />
    public partial class RenameColumnsToSnakeCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DriverResults_Drivers_DriverId",
                table: "DriverResults");

            migrationBuilder.DropForeignKey(
                name: "FK_DriverResults_Sessions_SessionId",
                table: "DriverResults");

            migrationBuilder.DropForeignKey(
                name: "FK_Drivers_Constructors_ConstructorId",
                table: "Drivers");

            migrationBuilder.DropForeignKey(
                name: "FK_Predictions_Drivers_DriverTopOneId",
                table: "Predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_Predictions_Drivers_DriverTopThreeId",
                table: "Predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_Predictions_Drivers_DriverTopTwoId",
                table: "Predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_Predictions_Sessions_SessionId",
                table: "Predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_Predictions_Users_UserId",
                table: "Predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_GrandPrix_GrandPrixId",
                table: "Sessions");

            migrationBuilder.DropForeignKey(
                name: "FK_Titles_Users_UserId",
                table: "Titles");

            migrationBuilder.DropForeignKey(
                name: "FK_UserInChampionships_UsersChampionships_ChampionshipId",
                table: "UserInChampionships");

            migrationBuilder.DropForeignKey(
                name: "FK_UserInChampionships_Users_UserId",
                table: "UserInChampionships");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersChampionships_Users_CreatedByUserId",
                table: "UsersChampionships");

            migrationBuilder.RenameColumn(
                name: "Year",
                table: "UsersChampionships",
                newName: "year");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "UsersChampionships",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "InviteCode",
                table: "UsersChampionships",
                newName: "invite_code");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "UsersChampionships",
                newName: "created_by_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_UsersChampionships_InviteCode",
                table: "UsersChampionships",
                newName: "IX_UsersChampionships_invite_code");

            migrationBuilder.RenameIndex(
                name: "IX_UsersChampionships_CreatedByUserId",
                table: "UsersChampionships",
                newName: "IX_UsersChampionships_created_by_user_id");

            migrationBuilder.RenameColumn(
                name: "Points",
                table: "Users",
                newName: "points");

            migrationBuilder.RenameColumn(
                name: "Nickname",
                table: "Users",
                newName: "nickname");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Users",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "VkId",
                table: "Users",
                newName: "vk_id");

            migrationBuilder.RenameColumn(
                name: "TelegramId",
                table: "Users",
                newName: "telegram_id");

            migrationBuilder.RenameIndex(
                name: "IX_Users_VkId",
                table: "Users",
                newName: "IX_Users_vk_id");

            migrationBuilder.RenameIndex(
                name: "IX_Users_TelegramId",
                table: "Users",
                newName: "IX_Users_telegram_id");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "UserInChampionships",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "UserInChampionships",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "TotalPoints",
                table: "UserInChampionships",
                newName: "total_points");

            migrationBuilder.RenameColumn(
                name: "JoinedAt",
                table: "UserInChampionships",
                newName: "joined_at");

            migrationBuilder.RenameColumn(
                name: "ChampionshipId",
                table: "UserInChampionships",
                newName: "championship_id");

            migrationBuilder.RenameIndex(
                name: "IX_UserInChampionships_UserId",
                table: "UserInChampionships",
                newName: "IX_UserInChampionships_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_UserInChampionships_ChampionshipId",
                table: "UserInChampionships",
                newName: "IX_UserInChampionships_championship_id");

            migrationBuilder.RenameColumn(
                name: "Year",
                table: "Titles",
                newName: "year");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Titles",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Titles",
                newName: "user_id");

            migrationBuilder.RenameIndex(
                name: "IX_Titles_UserId_Year",
                table: "Titles",
                newName: "IX_Titles_user_id_year");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Sessions",
                newName: "type");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Sessions",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Sessions",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Sessions",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "GrandPrixId",
                table: "Sessions",
                newName: "grand_prix_id");

            migrationBuilder.RenameColumn(
                name: "DateStart",
                table: "Sessions",
                newName: "date_start");

            migrationBuilder.RenameColumn(
                name: "DateEnd",
                table: "Sessions",
                newName: "date_end");

            migrationBuilder.RenameIndex(
                name: "IX_Sessions_GrandPrixId",
                table: "Sessions",
                newName: "IX_Sessions_grand_prix_id");

            migrationBuilder.RenameColumn(
                name: "Year",
                table: "Seasons",
                newName: "year");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Seasons",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "TitlesAwardedAt",
                table: "Seasons",
                newName: "titles_awarded_at");

            migrationBuilder.RenameColumn(
                name: "IsCalendarComplete",
                table: "Seasons",
                newName: "is_calendar_complete");

            migrationBuilder.RenameIndex(
                name: "IX_Seasons_Year",
                table: "Seasons",
                newName: "IX_Seasons_year");

            migrationBuilder.RenameColumn(
                name: "Edited",
                table: "Predictions",
                newName: "edited");

            migrationBuilder.RenameColumn(
                name: "Created",
                table: "Predictions",
                newName: "created");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Predictions",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Predictions",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "TotalPointsForThisPrediction",
                table: "Predictions",
                newName: "total_points");

            migrationBuilder.RenameColumn(
                name: "SessionId",
                table: "Predictions",
                newName: "session_id");

            migrationBuilder.RenameColumn(
                name: "DriverTopTwoId",
                table: "Predictions",
                newName: "driver_top_two_id");

            migrationBuilder.RenameColumn(
                name: "DriverTopThreeId",
                table: "Predictions",
                newName: "driver_top_three_id");

            migrationBuilder.RenameColumn(
                name: "DriverTopOneId",
                table: "Predictions",
                newName: "driver_top_one_id");

            migrationBuilder.RenameColumn(
                name: "BestSessionLapTimeMs",
                table: "Predictions",
                newName: "best_session_lap_time_ms");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_UserId_SessionId",
                table: "Predictions",
                newName: "IX_Predictions_user_id_session_id");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_SessionId",
                table: "Predictions",
                newName: "IX_Predictions_session_id");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_DriverTopTwoId",
                table: "Predictions",
                newName: "IX_Predictions_driver_top_two_id");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_DriverTopThreeId",
                table: "Predictions",
                newName: "IX_Predictions_driver_top_three_id");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_DriverTopOneId",
                table: "Predictions",
                newName: "IX_Predictions_driver_top_one_id");

            migrationBuilder.RenameColumn(
                name: "Year",
                table: "GrandPrix",
                newName: "year");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "GrandPrix",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Country",
                table: "GrandPrix",
                newName: "country");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "GrandPrix",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "RoundNumber",
                table: "GrandPrix",
                newName: "round_number");

            migrationBuilder.RenameColumn(
                name: "CircuitName",
                table: "GrandPrix",
                newName: "circuit_name");

            migrationBuilder.RenameIndex(
                name: "IX_GrandPrix_Year_RoundNumber",
                table: "GrandPrix",
                newName: "IX_GrandPrix_year_round_number");

            migrationBuilder.RenameColumn(
                name: "Points",
                table: "Drivers",
                newName: "points");

            migrationBuilder.RenameColumn(
                name: "Number",
                table: "Drivers",
                newName: "number");

            migrationBuilder.RenameColumn(
                name: "Nationality",
                table: "Drivers",
                newName: "nationality");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Drivers",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "LastName",
                table: "Drivers",
                newName: "last_name");

            migrationBuilder.RenameColumn(
                name: "FirstName",
                table: "Drivers",
                newName: "first_name");

            migrationBuilder.RenameColumn(
                name: "ConstructorId",
                table: "Drivers",
                newName: "constructor_id");

            migrationBuilder.RenameIndex(
                name: "IX_Drivers_Number",
                table: "Drivers",
                newName: "IX_Drivers_number");

            migrationBuilder.RenameIndex(
                name: "IX_Drivers_ConstructorId",
                table: "Drivers",
                newName: "IX_Drivers_constructor_id");

            migrationBuilder.RenameColumn(
                name: "Position",
                table: "DriverResults",
                newName: "position");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "DriverResults",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "SessionId",
                table: "DriverResults",
                newName: "session_id");

            migrationBuilder.RenameColumn(
                name: "DriverId",
                table: "DriverResults",
                newName: "driver_id");

            migrationBuilder.RenameColumn(
                name: "BestLapTimeMs",
                table: "DriverResults",
                newName: "best_lap_time_ms");

            migrationBuilder.RenameIndex(
                name: "IX_DriverResults_SessionId_Position",
                table: "DriverResults",
                newName: "IX_DriverResults_session_id_position");

            migrationBuilder.RenameIndex(
                name: "IX_DriverResults_SessionId_DriverId",
                table: "DriverResults",
                newName: "IX_DriverResults_session_id_driver_id");

            migrationBuilder.RenameIndex(
                name: "IX_DriverResults_DriverId",
                table: "DriverResults",
                newName: "IX_DriverResults_driver_id");

            migrationBuilder.RenameColumn(
                name: "Points",
                table: "Constructors",
                newName: "points");

            migrationBuilder.RenameColumn(
                name: "Nationality",
                table: "Constructors",
                newName: "nationality");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Constructors",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Constructors",
                newName: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_DriverResults_Drivers_driver_id",
                table: "DriverResults",
                column: "driver_id",
                principalTable: "Drivers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DriverResults_Sessions_session_id",
                table: "DriverResults",
                column: "session_id",
                principalTable: "Sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Drivers_Constructors_constructor_id",
                table: "Drivers",
                column: "constructor_id",
                principalTable: "Constructors",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Predictions_Drivers_driver_top_one_id",
                table: "Predictions",
                column: "driver_top_one_id",
                principalTable: "Drivers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Predictions_Drivers_driver_top_three_id",
                table: "Predictions",
                column: "driver_top_three_id",
                principalTable: "Drivers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Predictions_Drivers_driver_top_two_id",
                table: "Predictions",
                column: "driver_top_two_id",
                principalTable: "Drivers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Predictions_Sessions_session_id",
                table: "Predictions",
                column: "session_id",
                principalTable: "Sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Predictions_Users_user_id",
                table: "Predictions",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_GrandPrix_grand_prix_id",
                table: "Sessions",
                column: "grand_prix_id",
                principalTable: "GrandPrix",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Titles_Users_user_id",
                table: "Titles",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserInChampionships_UsersChampionships_championship_id",
                table: "UserInChampionships",
                column: "championship_id",
                principalTable: "UsersChampionships",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserInChampionships_Users_user_id",
                table: "UserInChampionships",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersChampionships_Users_created_by_user_id",
                table: "UsersChampionships",
                column: "created_by_user_id",
                principalTable: "Users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DriverResults_Drivers_driver_id",
                table: "DriverResults");

            migrationBuilder.DropForeignKey(
                name: "FK_DriverResults_Sessions_session_id",
                table: "DriverResults");

            migrationBuilder.DropForeignKey(
                name: "FK_Drivers_Constructors_constructor_id",
                table: "Drivers");

            migrationBuilder.DropForeignKey(
                name: "FK_Predictions_Drivers_driver_top_one_id",
                table: "Predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_Predictions_Drivers_driver_top_three_id",
                table: "Predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_Predictions_Drivers_driver_top_two_id",
                table: "Predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_Predictions_Sessions_session_id",
                table: "Predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_Predictions_Users_user_id",
                table: "Predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_Sessions_GrandPrix_grand_prix_id",
                table: "Sessions");

            migrationBuilder.DropForeignKey(
                name: "FK_Titles_Users_user_id",
                table: "Titles");

            migrationBuilder.DropForeignKey(
                name: "FK_UserInChampionships_UsersChampionships_championship_id",
                table: "UserInChampionships");

            migrationBuilder.DropForeignKey(
                name: "FK_UserInChampionships_Users_user_id",
                table: "UserInChampionships");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersChampionships_Users_created_by_user_id",
                table: "UsersChampionships");

            migrationBuilder.RenameColumn(
                name: "year",
                table: "UsersChampionships",
                newName: "Year");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "UsersChampionships",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "invite_code",
                table: "UsersChampionships",
                newName: "InviteCode");

            migrationBuilder.RenameColumn(
                name: "created_by_user_id",
                table: "UsersChampionships",
                newName: "CreatedByUserId");

            migrationBuilder.RenameIndex(
                name: "IX_UsersChampionships_invite_code",
                table: "UsersChampionships",
                newName: "IX_UsersChampionships_InviteCode");

            migrationBuilder.RenameIndex(
                name: "IX_UsersChampionships_created_by_user_id",
                table: "UsersChampionships",
                newName: "IX_UsersChampionships_CreatedByUserId");

            migrationBuilder.RenameColumn(
                name: "points",
                table: "Users",
                newName: "Points");

            migrationBuilder.RenameColumn(
                name: "nickname",
                table: "Users",
                newName: "Nickname");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Users",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "vk_id",
                table: "Users",
                newName: "VkId");

            migrationBuilder.RenameColumn(
                name: "telegram_id",
                table: "Users",
                newName: "TelegramId");

            migrationBuilder.RenameIndex(
                name: "IX_Users_vk_id",
                table: "Users",
                newName: "IX_Users_VkId");

            migrationBuilder.RenameIndex(
                name: "IX_Users_telegram_id",
                table: "Users",
                newName: "IX_Users_TelegramId");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "UserInChampionships",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "UserInChampionships",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "total_points",
                table: "UserInChampionships",
                newName: "TotalPoints");

            migrationBuilder.RenameColumn(
                name: "joined_at",
                table: "UserInChampionships",
                newName: "JoinedAt");

            migrationBuilder.RenameColumn(
                name: "championship_id",
                table: "UserInChampionships",
                newName: "ChampionshipId");

            migrationBuilder.RenameIndex(
                name: "IX_UserInChampionships_user_id",
                table: "UserInChampionships",
                newName: "IX_UserInChampionships_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserInChampionships_championship_id",
                table: "UserInChampionships",
                newName: "IX_UserInChampionships_ChampionshipId");

            migrationBuilder.RenameColumn(
                name: "year",
                table: "Titles",
                newName: "Year");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Titles",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "Titles",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Titles_user_id_year",
                table: "Titles",
                newName: "IX_Titles_UserId_Year");

            migrationBuilder.RenameColumn(
                name: "type",
                table: "Sessions",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "Sessions",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Sessions",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Sessions",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "grand_prix_id",
                table: "Sessions",
                newName: "GrandPrixId");

            migrationBuilder.RenameColumn(
                name: "date_start",
                table: "Sessions",
                newName: "DateStart");

            migrationBuilder.RenameColumn(
                name: "date_end",
                table: "Sessions",
                newName: "DateEnd");

            migrationBuilder.RenameIndex(
                name: "IX_Sessions_grand_prix_id",
                table: "Sessions",
                newName: "IX_Sessions_GrandPrixId");

            migrationBuilder.RenameColumn(
                name: "year",
                table: "Seasons",
                newName: "Year");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Seasons",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "titles_awarded_at",
                table: "Seasons",
                newName: "TitlesAwardedAt");

            migrationBuilder.RenameColumn(
                name: "is_calendar_complete",
                table: "Seasons",
                newName: "IsCalendarComplete");

            migrationBuilder.RenameIndex(
                name: "IX_Seasons_year",
                table: "Seasons",
                newName: "IX_Seasons_Year");

            migrationBuilder.RenameColumn(
                name: "edited",
                table: "Predictions",
                newName: "Edited");

            migrationBuilder.RenameColumn(
                name: "created",
                table: "Predictions",
                newName: "Created");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Predictions",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "Predictions",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "total_points",
                table: "Predictions",
                newName: "TotalPointsForThisPrediction");

            migrationBuilder.RenameColumn(
                name: "session_id",
                table: "Predictions",
                newName: "SessionId");

            migrationBuilder.RenameColumn(
                name: "driver_top_two_id",
                table: "Predictions",
                newName: "DriverTopTwoId");

            migrationBuilder.RenameColumn(
                name: "driver_top_three_id",
                table: "Predictions",
                newName: "DriverTopThreeId");

            migrationBuilder.RenameColumn(
                name: "driver_top_one_id",
                table: "Predictions",
                newName: "DriverTopOneId");

            migrationBuilder.RenameColumn(
                name: "best_session_lap_time_ms",
                table: "Predictions",
                newName: "BestSessionLapTimeMs");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_user_id_session_id",
                table: "Predictions",
                newName: "IX_Predictions_UserId_SessionId");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_session_id",
                table: "Predictions",
                newName: "IX_Predictions_SessionId");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_driver_top_two_id",
                table: "Predictions",
                newName: "IX_Predictions_DriverTopTwoId");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_driver_top_three_id",
                table: "Predictions",
                newName: "IX_Predictions_DriverTopThreeId");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_driver_top_one_id",
                table: "Predictions",
                newName: "IX_Predictions_DriverTopOneId");

            migrationBuilder.RenameColumn(
                name: "year",
                table: "GrandPrix",
                newName: "Year");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "GrandPrix",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "country",
                table: "GrandPrix",
                newName: "Country");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "GrandPrix",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "round_number",
                table: "GrandPrix",
                newName: "RoundNumber");

            migrationBuilder.RenameColumn(
                name: "circuit_name",
                table: "GrandPrix",
                newName: "CircuitName");

            migrationBuilder.RenameIndex(
                name: "IX_GrandPrix_year_round_number",
                table: "GrandPrix",
                newName: "IX_GrandPrix_Year_RoundNumber");

            migrationBuilder.RenameColumn(
                name: "points",
                table: "Drivers",
                newName: "Points");

            migrationBuilder.RenameColumn(
                name: "number",
                table: "Drivers",
                newName: "Number");

            migrationBuilder.RenameColumn(
                name: "nationality",
                table: "Drivers",
                newName: "Nationality");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Drivers",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "last_name",
                table: "Drivers",
                newName: "LastName");

            migrationBuilder.RenameColumn(
                name: "first_name",
                table: "Drivers",
                newName: "FirstName");

            migrationBuilder.RenameColumn(
                name: "constructor_id",
                table: "Drivers",
                newName: "ConstructorId");

            migrationBuilder.RenameIndex(
                name: "IX_Drivers_number",
                table: "Drivers",
                newName: "IX_Drivers_Number");

            migrationBuilder.RenameIndex(
                name: "IX_Drivers_constructor_id",
                table: "Drivers",
                newName: "IX_Drivers_ConstructorId");

            migrationBuilder.RenameColumn(
                name: "position",
                table: "DriverResults",
                newName: "Position");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "DriverResults",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "session_id",
                table: "DriverResults",
                newName: "SessionId");

            migrationBuilder.RenameColumn(
                name: "driver_id",
                table: "DriverResults",
                newName: "DriverId");

            migrationBuilder.RenameColumn(
                name: "best_lap_time_ms",
                table: "DriverResults",
                newName: "BestLapTimeMs");

            migrationBuilder.RenameIndex(
                name: "IX_DriverResults_session_id_position",
                table: "DriverResults",
                newName: "IX_DriverResults_SessionId_Position");

            migrationBuilder.RenameIndex(
                name: "IX_DriverResults_session_id_driver_id",
                table: "DriverResults",
                newName: "IX_DriverResults_SessionId_DriverId");

            migrationBuilder.RenameIndex(
                name: "IX_DriverResults_driver_id",
                table: "DriverResults",
                newName: "IX_DriverResults_DriverId");

            migrationBuilder.RenameColumn(
                name: "points",
                table: "Constructors",
                newName: "Points");

            migrationBuilder.RenameColumn(
                name: "nationality",
                table: "Constructors",
                newName: "Nationality");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Constructors",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Constructors",
                newName: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DriverResults_Drivers_DriverId",
                table: "DriverResults",
                column: "DriverId",
                principalTable: "Drivers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DriverResults_Sessions_SessionId",
                table: "DriverResults",
                column: "SessionId",
                principalTable: "Sessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Drivers_Constructors_ConstructorId",
                table: "Drivers",
                column: "ConstructorId",
                principalTable: "Constructors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Predictions_Drivers_DriverTopOneId",
                table: "Predictions",
                column: "DriverTopOneId",
                principalTable: "Drivers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Predictions_Drivers_DriverTopThreeId",
                table: "Predictions",
                column: "DriverTopThreeId",
                principalTable: "Drivers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Predictions_Drivers_DriverTopTwoId",
                table: "Predictions",
                column: "DriverTopTwoId",
                principalTable: "Drivers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Predictions_Sessions_SessionId",
                table: "Predictions",
                column: "SessionId",
                principalTable: "Sessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Predictions_Users_UserId",
                table: "Predictions",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sessions_GrandPrix_GrandPrixId",
                table: "Sessions",
                column: "GrandPrixId",
                principalTable: "GrandPrix",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Titles_Users_UserId",
                table: "Titles",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserInChampionships_UsersChampionships_ChampionshipId",
                table: "UserInChampionships",
                column: "ChampionshipId",
                principalTable: "UsersChampionships",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserInChampionships_Users_UserId",
                table: "UserInChampionships",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersChampionships_Users_CreatedByUserId",
                table: "UsersChampionships",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
