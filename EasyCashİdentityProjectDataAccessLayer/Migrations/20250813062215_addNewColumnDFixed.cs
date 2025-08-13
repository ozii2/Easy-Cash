using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EasyCashİdentityProjectDataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class addNewColumnDFixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CustomerAccounts_AppUserId",
                table: "CustomerAccounts");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "CustomerAccounts");

            migrationBuilder.AddColumn<int>(
                name: "AppUserId1",
                table: "CustomerAccounts",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomerAccounts_AppUserId",
                table: "CustomerAccounts",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerAccounts_AppUserId1",
                table: "CustomerAccounts",
                column: "AppUserId1",
                unique: true,
                filter: "[AppUserId1] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerAccounts_AspNetUsers_AppUserId1",
                table: "CustomerAccounts",
                column: "AppUserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerAccounts_AspNetUsers_AppUserId1",
                table: "CustomerAccounts");

            migrationBuilder.DropIndex(
                name: "IX_CustomerAccounts_AppUserId",
                table: "CustomerAccounts");

            migrationBuilder.DropIndex(
                name: "IX_CustomerAccounts_AppUserId1",
                table: "CustomerAccounts");

            migrationBuilder.DropColumn(
                name: "AppUserId1",
                table: "CustomerAccounts");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "CustomerAccounts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomerAccounts_AppUserId",
                table: "CustomerAccounts",
                column: "AppUserId",
                unique: true);
        }
    }
}
