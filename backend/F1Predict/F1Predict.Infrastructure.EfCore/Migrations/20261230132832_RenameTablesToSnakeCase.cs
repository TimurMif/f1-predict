using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace F1Predict.Infrastructure.EfCore.Migrations
{
    /// <inheritdoc />
    public partial class RenameTablesToSnakeCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Titles",
                table: "Titles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Sessions",
                table: "Sessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Seasons",
                table: "Seasons");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Predictions",
                table: "Predictions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Drivers",
                table: "Drivers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Constructors",
                table: "Constructors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsersChampionships",
                table: "UsersChampionships");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserInChampionships",
                table: "UserInChampionships");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GrandPrix",
                table: "GrandPrix");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DriverResults",
                table: "DriverResults");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "users");

            migrationBuilder.RenameTable(
                name: "Titles",
                newName: "titles");

            migrationBuilder.RenameTable(
                name: "Sessions",
                newName: "sessions");

            migrationBuilder.RenameTable(
                name: "Seasons",
                newName: "seasons");

            migrationBuilder.RenameTable(
                name: "Predictions",
                newName: "predictions");

            migrationBuilder.RenameTable(
                name: "Drivers",
                newName: "drivers");

            migrationBuilder.RenameTable(
                name: "Constructors",
                newName: "constructors");

            migrationBuilder.RenameTable(
                name: "UsersChampionships",
                newName: "users_championships");

            migrationBuilder.RenameTable(
                name: "UserInChampionships",
                newName: "user_in_championships");

            migrationBuilder.RenameTable(
                name: "GrandPrix",
                newName: "grand_prix");

            migrationBuilder.RenameTable(
                name: "DriverResults",
                newName: "driver_results");

            migrationBuilder.RenameIndex(
                name: "IX_Users_vk_id",
                table: "users",
                newName: "IX_users_vk_id");

            migrationBuilder.RenameIndex(
                name: "IX_Users_telegram_id",
                table: "users",
                newName: "IX_users_telegram_id");

            migrationBuilder.RenameIndex(
                name: "IX_Titles_user_id_year",
                table: "titles",
                newName: "IX_titles_user_id_year");

            migrationBuilder.RenameIndex(
                name: "IX_Sessions_grand_prix_id",
                table: "sessions",
                newName: "IX_sessions_grand_prix_id");

            migrationBuilder.RenameIndex(
                name: "IX_Seasons_year",
                table: "seasons",
                newName: "IX_seasons_year");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_user_id_session_id",
                table: "predictions",
                newName: "IX_predictions_user_id_session_id");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_session_id",
                table: "predictions",
                newName: "IX_predictions_session_id");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_driver_top_two_id",
                table: "predictions",
                newName: "IX_predictions_driver_top_two_id");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_driver_top_three_id",
                table: "predictions",
                newName: "IX_predictions_driver_top_three_id");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_driver_top_one_id",
                table: "predictions",
                newName: "IX_predictions_driver_top_one_id");

            migrationBuilder.RenameIndex(
                name: "IX_Drivers_number",
                table: "drivers",
                newName: "IX_drivers_number");

            migrationBuilder.RenameIndex(
                name: "IX_Drivers_constructor_id",
                table: "drivers",
                newName: "IX_drivers_constructor_id");

            migrationBuilder.RenameIndex(
                name: "IX_UsersChampionships_invite_code",
                table: "users_championships",
                newName: "IX_users_championships_invite_code");

            migrationBuilder.RenameIndex(
                name: "IX_UsersChampionships_created_by_user_id",
                table: "users_championships",
                newName: "IX_users_championships_created_by_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_UserInChampionships_user_id",
                table: "user_in_championships",
                newName: "IX_user_in_championships_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_UserInChampionships_championship_id",
                table: "user_in_championships",
                newName: "IX_user_in_championships_championship_id");

            migrationBuilder.RenameIndex(
                name: "IX_GrandPrix_year_round_number",
                table: "grand_prix",
                newName: "IX_grand_prix_year_round_number");

            migrationBuilder.RenameIndex(
                name: "IX_DriverResults_session_id_position",
                table: "driver_results",
                newName: "IX_driver_results_session_id_position");

            migrationBuilder.RenameIndex(
                name: "IX_DriverResults_session_id_driver_id",
                table: "driver_results",
                newName: "IX_driver_results_session_id_driver_id");

            migrationBuilder.RenameIndex(
                name: "IX_DriverResults_driver_id",
                table: "driver_results",
                newName: "IX_driver_results_driver_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_users",
                table: "users",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_titles",
                table: "titles",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_sessions",
                table: "sessions",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_seasons",
                table: "seasons",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_predictions",
                table: "predictions",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_drivers",
                table: "drivers",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_constructors",
                table: "constructors",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_users_championships",
                table: "users_championships",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_user_in_championships",
                table: "user_in_championships",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_grand_prix",
                table: "grand_prix",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_driver_results",
                table: "driver_results",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_driver_results_drivers_driver_id",
                table: "driver_results",
                column: "driver_id",
                principalTable: "drivers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_driver_results_sessions_session_id",
                table: "driver_results",
                column: "session_id",
                principalTable: "sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_drivers_constructors_constructor_id",
                table: "drivers",
                column: "constructor_id",
                principalTable: "constructors",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_predictions_drivers_driver_top_one_id",
                table: "predictions",
                column: "driver_top_one_id",
                principalTable: "drivers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_predictions_drivers_driver_top_three_id",
                table: "predictions",
                column: "driver_top_three_id",
                principalTable: "drivers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_predictions_drivers_driver_top_two_id",
                table: "predictions",
                column: "driver_top_two_id",
                principalTable: "drivers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_predictions_sessions_session_id",
                table: "predictions",
                column: "session_id",
                principalTable: "sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_predictions_users_user_id",
                table: "predictions",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_sessions_grand_prix_grand_prix_id",
                table: "sessions",
                column: "grand_prix_id",
                principalTable: "grand_prix",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_titles_users_user_id",
                table: "titles",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_in_championships_users_championships_championship_id",
                table: "user_in_championships",
                column: "championship_id",
                principalTable: "users_championships",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_in_championships_users_user_id",
                table: "user_in_championships",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_users_championships_users_created_by_user_id",
                table: "users_championships",
                column: "created_by_user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_driver_results_drivers_driver_id",
                table: "driver_results");

            migrationBuilder.DropForeignKey(
                name: "FK_driver_results_sessions_session_id",
                table: "driver_results");

            migrationBuilder.DropForeignKey(
                name: "FK_drivers_constructors_constructor_id",
                table: "drivers");

            migrationBuilder.DropForeignKey(
                name: "FK_predictions_drivers_driver_top_one_id",
                table: "predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_predictions_drivers_driver_top_three_id",
                table: "predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_predictions_drivers_driver_top_two_id",
                table: "predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_predictions_sessions_session_id",
                table: "predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_predictions_users_user_id",
                table: "predictions");

            migrationBuilder.DropForeignKey(
                name: "FK_sessions_grand_prix_grand_prix_id",
                table: "sessions");

            migrationBuilder.DropForeignKey(
                name: "FK_titles_users_user_id",
                table: "titles");

            migrationBuilder.DropForeignKey(
                name: "FK_user_in_championships_users_championships_championship_id",
                table: "user_in_championships");

            migrationBuilder.DropForeignKey(
                name: "FK_user_in_championships_users_user_id",
                table: "user_in_championships");

            migrationBuilder.DropForeignKey(
                name: "FK_users_championships_users_created_by_user_id",
                table: "users_championships");

            migrationBuilder.DropPrimaryKey(
                name: "PK_users",
                table: "users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_titles",
                table: "titles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_sessions",
                table: "sessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_seasons",
                table: "seasons");

            migrationBuilder.DropPrimaryKey(
                name: "PK_predictions",
                table: "predictions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_drivers",
                table: "drivers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_constructors",
                table: "constructors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_users_championships",
                table: "users_championships");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user_in_championships",
                table: "user_in_championships");

            migrationBuilder.DropPrimaryKey(
                name: "PK_grand_prix",
                table: "grand_prix");

            migrationBuilder.DropPrimaryKey(
                name: "PK_driver_results",
                table: "driver_results");

            migrationBuilder.RenameTable(
                name: "users",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "titles",
                newName: "Titles");

            migrationBuilder.RenameTable(
                name: "sessions",
                newName: "Sessions");

            migrationBuilder.RenameTable(
                name: "seasons",
                newName: "Seasons");

            migrationBuilder.RenameTable(
                name: "predictions",
                newName: "Predictions");

            migrationBuilder.RenameTable(
                name: "drivers",
                newName: "Drivers");

            migrationBuilder.RenameTable(
                name: "constructors",
                newName: "Constructors");

            migrationBuilder.RenameTable(
                name: "users_championships",
                newName: "UsersChampionships");

            migrationBuilder.RenameTable(
                name: "user_in_championships",
                newName: "UserInChampionships");

            migrationBuilder.RenameTable(
                name: "grand_prix",
                newName: "GrandPrix");

            migrationBuilder.RenameTable(
                name: "driver_results",
                newName: "DriverResults");

            migrationBuilder.RenameIndex(
                name: "IX_users_vk_id",
                table: "Users",
                newName: "IX_Users_vk_id");

            migrationBuilder.RenameIndex(
                name: "IX_users_telegram_id",
                table: "Users",
                newName: "IX_Users_telegram_id");

            migrationBuilder.RenameIndex(
                name: "IX_titles_user_id_year",
                table: "Titles",
                newName: "IX_Titles_user_id_year");

            migrationBuilder.RenameIndex(
                name: "IX_sessions_grand_prix_id",
                table: "Sessions",
                newName: "IX_Sessions_grand_prix_id");

            migrationBuilder.RenameIndex(
                name: "IX_seasons_year",
                table: "Seasons",
                newName: "IX_Seasons_year");

            migrationBuilder.RenameIndex(
                name: "IX_predictions_user_id_session_id",
                table: "Predictions",
                newName: "IX_Predictions_user_id_session_id");

            migrationBuilder.RenameIndex(
                name: "IX_predictions_session_id",
                table: "Predictions",
                newName: "IX_Predictions_session_id");

            migrationBuilder.RenameIndex(
                name: "IX_predictions_driver_top_two_id",
                table: "Predictions",
                newName: "IX_Predictions_driver_top_two_id");

            migrationBuilder.RenameIndex(
                name: "IX_predictions_driver_top_three_id",
                table: "Predictions",
                newName: "IX_Predictions_driver_top_three_id");

            migrationBuilder.RenameIndex(
                name: "IX_predictions_driver_top_one_id",
                table: "Predictions",
                newName: "IX_Predictions_driver_top_one_id");

            migrationBuilder.RenameIndex(
                name: "IX_drivers_number",
                table: "Drivers",
                newName: "IX_Drivers_number");

            migrationBuilder.RenameIndex(
                name: "IX_drivers_constructor_id",
                table: "Drivers",
                newName: "IX_Drivers_constructor_id");

            migrationBuilder.RenameIndex(
                name: "IX_users_championships_invite_code",
                table: "UsersChampionships",
                newName: "IX_UsersChampionships_invite_code");

            migrationBuilder.RenameIndex(
                name: "IX_users_championships_created_by_user_id",
                table: "UsersChampionships",
                newName: "IX_UsersChampionships_created_by_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_user_in_championships_user_id",
                table: "UserInChampionships",
                newName: "IX_UserInChampionships_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_user_in_championships_championship_id",
                table: "UserInChampionships",
                newName: "IX_UserInChampionships_championship_id");

            migrationBuilder.RenameIndex(
                name: "IX_grand_prix_year_round_number",
                table: "GrandPrix",
                newName: "IX_GrandPrix_year_round_number");

            migrationBuilder.RenameIndex(
                name: "IX_driver_results_session_id_position",
                table: "DriverResults",
                newName: "IX_DriverResults_session_id_position");

            migrationBuilder.RenameIndex(
                name: "IX_driver_results_session_id_driver_id",
                table: "DriverResults",
                newName: "IX_DriverResults_session_id_driver_id");

            migrationBuilder.RenameIndex(
                name: "IX_driver_results_driver_id",
                table: "DriverResults",
                newName: "IX_DriverResults_driver_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Titles",
                table: "Titles",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Sessions",
                table: "Sessions",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Seasons",
                table: "Seasons",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Predictions",
                table: "Predictions",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Drivers",
                table: "Drivers",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Constructors",
                table: "Constructors",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsersChampionships",
                table: "UsersChampionships",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserInChampionships",
                table: "UserInChampionships",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GrandPrix",
                table: "GrandPrix",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DriverResults",
                table: "DriverResults",
                column: "id");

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
    }
}
