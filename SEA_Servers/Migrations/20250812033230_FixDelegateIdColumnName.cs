using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEA_Servers.Migrations
{
    /// <inheritdoc />
    public partial class FixDelegateIdColumnName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeptCode",
                table: "Sections");

            migrationBuilder.DropColumn(
                name: "SEA_DIR",
                table: "SEAServers");

            migrationBuilder.DropColumn(
                name: "SEA_DIR_Email",
                table: "SEAServers");

            migrationBuilder.DropColumn(
                name: "SEA_Delegate_Email",
                table: "SEAServers");

            migrationBuilder.DropColumn(
                name: "SEA_GD",
                table: "SEAServers");

            migrationBuilder.DropColumn(
                name: "SEA_SM",
                table: "SEAServers");

            migrationBuilder.DropColumn(
                name: "SEA_SM_Email",
                table: "SEAServers");

            migrationBuilder.RenameColumn(
                name: "DelegatieId",
                table: "SectionDelegates",
                newName: "DelegateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DelegateId",
                table: "SectionDelegates",
                newName: "DelegatieId");

            migrationBuilder.AddColumn<string>(
                name: "DeptCode",
                table: "Sections",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SEA_DIR",
                table: "SEAServers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SEA_DIR_Email",
                table: "SEAServers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SEA_Delegate_Email",
                table: "SEAServers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SEA_GD",
                table: "SEAServers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SEA_SM",
                table: "SEAServers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SEA_SM_Email",
                table: "SEAServers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }
    }
}
