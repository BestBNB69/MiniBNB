using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniBNB.Migrations
{
    /// <inheritdoc />
    public partial class user_host_id : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserHostRoles_Users_CoHostId",
                table: "UserHostRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserHostRoles",
                table: "UserHostRoles");

            migrationBuilder.AlterColumn<Guid>(
                name: "ListingId",
                table: "UserHostRoles",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "CoHostId",
                table: "UserHostRoles",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "UserHostRoles",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserHostRoles",
                table: "UserHostRoles",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UserHostRoles_HostId",
                table: "UserHostRoles",
                column: "HostId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserHostRoles_Users_CoHostId",
                table: "UserHostRoles",
                column: "CoHostId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserHostRoles_Users_CoHostId",
                table: "UserHostRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserHostRoles",
                table: "UserHostRoles");

            migrationBuilder.DropIndex(
                name: "IX_UserHostRoles_HostId",
                table: "UserHostRoles");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "UserHostRoles");

            migrationBuilder.AlterColumn<Guid>(
                name: "ListingId",
                table: "UserHostRoles",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CoHostId",
                table: "UserHostRoles",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserHostRoles",
                table: "UserHostRoles",
                columns: new[] { "HostId", "CoHostId", "ListingId" });

            migrationBuilder.AddForeignKey(
                name: "FK_UserHostRoles_Users_CoHostId",
                table: "UserHostRoles",
                column: "CoHostId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
