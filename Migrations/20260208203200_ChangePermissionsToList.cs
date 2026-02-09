using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniBNB.Migrations
{
    public partial class ChangePermissionsToList : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int[]>(
                name: "Permissions",
                table: "UserHostRoles",
                type: "integer[]",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: false
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Permissions",
                table: "UserHostRoles",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int[]),
                oldType: "integer[]",
                oldNullable: true
            );
        }
    }
}
