using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EasyCashİdentityProjectDataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class mig_CustomerAccountProcess_add_description : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "CustomerAccounts",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue:"");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "CustomerAccounts");
        }
    }
}
