using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace F1Predict.Infrastructure.EfCore.Migrations
{
    /// <inheritdoc />
    public partial class FixUserIndexFilters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_users_telegram_id",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_vk_id",
                table: "users");

            migrationBuilder.CreateIndex(
                name: "IX_users_telegram_id",
                table: "users",
                column: "telegram_id",
                unique: true,
                filter: "\"telegram_id\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_users_vk_id",
                table: "users",
                column: "vk_id",
                unique: true,
                filter: "\"vk_id\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_users_telegram_id",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_vk_id",
                table: "users");

            migrationBuilder.CreateIndex(
                name: "IX_users_telegram_id",
                table: "users",
                column: "telegram_id",
                unique: true,
                filter: "\"TelegramId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_users_vk_id",
                table: "users",
                column: "vk_id",
                unique: true,
                filter: "\"VkId\" IS NOT NULL");
        }
    }
}
