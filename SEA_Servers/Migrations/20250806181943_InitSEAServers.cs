using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SEA_Servers.Migrations
{
    /// <inheritdoc />
    public partial class InitSEAServers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    DeptCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    DeptName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GdName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GdEmail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.DeptCode);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    PasswordSalt = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    PhotoBase64 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PhotoSource = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastLoginTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LoginCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Directors",
                columns: table => new
                {
                    DirId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DirName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DirEmail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DeptCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Directors", x => x.DirId);
                    table.ForeignKey(
                        name: "FK_Directors_Departments_DeptCode",
                        column: x => x.DeptCode,
                        principalTable: "Departments",
                        principalColumn: "DeptCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sections",
                columns: table => new
                {
                    SectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SectionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SectionEmail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SectionCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DeptCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    DirId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sections", x => x.SectionId);
                    table.ForeignKey(
                        name: "FK_Sections_Directors_DirId",
                        column: x => x.DirId,
                        principalTable: "Directors",
                        principalColumn: "DirId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SEAServers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SEA_IP = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SEA_APPLICATIONS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SEA_USERS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SEA_APPDB = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SEA_COMMENT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SEA_GD = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SEA_DIR = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SEA_DIR_Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SEA_SM = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SEA_SM_Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SEA_Delegate_Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ServerType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConfirmDismantled = table.Column<bool>(type: "bit", nullable: false),
                    ConfirmInactive = table.Column<bool>(type: "bit", nullable: false),
                    SectionId = table.Column<int>(type: "int", nullable: true),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    ModifiedByUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SEAServers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SEAServers_Sections_SectionId",
                        column: x => x.SectionId,
                        principalTable: "Sections",
                        principalColumn: "SectionId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_SEAServers_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_SEAServers_Users_ModifiedByUserId",
                        column: x => x.ModifiedByUserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SectionDelegates",
                columns: table => new
                {
                    DelegatieId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DelegateEmail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SectionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SectionDelegates", x => x.DelegatieId);
                    table.ForeignKey(
                        name: "FK_SectionDelegates_Sections_SectionId",
                        column: x => x.SectionId,
                        principalTable: "Sections",
                        principalColumn: "SectionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Directors_DeptCode",
                table: "Directors",
                column: "DeptCode");

            migrationBuilder.CreateIndex(
                name: "IX_SEAServers_CreatedByUserId",
                table: "SEAServers",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SEAServers_ModifiedByUserId",
                table: "SEAServers",
                column: "ModifiedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SEAServers_SectionId",
                table: "SEAServers",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionDelegates_SectionId",
                table: "SectionDelegates",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Sections_DirId",
                table: "Sections",
                column: "DirId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SEAServers");

            migrationBuilder.DropTable(
                name: "SectionDelegates");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Sections");

            migrationBuilder.DropTable(
                name: "Directors");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
