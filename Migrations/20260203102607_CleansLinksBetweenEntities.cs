using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniBNB.Migrations
{
    /// <inheritdoc />
    public partial class CleansLinksBetweenEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserHostRoles_Users_CoHostId",
                table: "UserHostRoles");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Listings",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.Sql(@"
                ALTER TABLE ""Listings"" 
                ALTER COLUMN ""Rating"" TYPE integer 
                USING CASE WHEN ""Rating"" = true THEN 1 ELSE 0 END;
            ");

            migrationBuilder.AlterColumn<int>(
                name: "Rating",
                table: "Listings",
                type: "integer",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<int[]>(
                name: "LocationTags",
                table: "Listings",
                type: "integer[]",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(int[]),
                oldType: "integer[]",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<int[]>(
                name: "EquipmentTags",
                table: "Listings",
                type: "integer[]",
                nullable: true,
                oldClrType: typeof(int[]),
                oldType: "integer[]");

            migrationBuilder.AddColumn<int>(
                name: "MaxPersons",
                table: "Listings",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql(@"
                ALTER TABLE ""Bookings""
                ALTER COLUMN ""Status"" TYPE integer
                USING ""Status""::integer;
            ");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Bookings",
                type: "integer",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Bookings",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Rating",
                table: "Bookings",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Bookings",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddForeignKey(
                name: "FK_UserHostRoles_Users_CoHostId",
                table: "UserHostRoles",
                column: "CoHostId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserHostRoles_Users_CoHostId",
                table: "UserHostRoles");

            migrationBuilder.DropColumn(
                name: "MaxPersons",
                table: "Listings");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Bookings");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Listings",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Rating",
                table: "Listings",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int[]>(
                name: "LocationTags",
                table: "Listings",
                type: "integer[]",
                maxLength: 10,
                nullable: false,
                defaultValue: new int[0],
                oldClrType: typeof(int[]),
                oldType: "integer[]",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<int[]>(
                name: "EquipmentTags",
                table: "Listings",
                type: "integer[]",
                nullable: false,
                defaultValue: new int[0],
                oldClrType: typeof(int[]),
                oldType: "integer[]",
                oldNullable: true);

            migrationBuilder.Sql(@"
                ALTER TABLE ""Bookings""
                ALTER COLUMN ""Status"" TYPE integer
                USING ""Status""::integer;
            ");



            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Bookings",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldMaxLength: 50);

            migrationBuilder.AddForeignKey(
                name: "FK_UserHostRoles_Users_CoHostId",
                table: "UserHostRoles",
                column: "CoHostId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
