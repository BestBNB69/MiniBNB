using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniBNB.Migrations
{
    /// <inheritdoc />
    public partial class RemovesRolesAndHostListingFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql("""
                ALTER TABLE "UserHostRoles"
                DROP CONSTRAINT IF EXISTS "FK_UserHostRoles_Roles_RoleId";
            """);

            migrationBuilder.Sql("""
                ALTER TABLE public."UserHostRoles"
                DROP COLUMN IF EXISTS "RoleId";
            """);

            migrationBuilder.Sql("""
                DROP TABLE IF EXISTS "Roles";
            """);

            migrationBuilder.Sql("""
                ALTER TABLE public."Listings"
                DROP CONSTRAINT IF EXISTS "FK_Listings_Users_Host";
            """);

            migrationBuilder.Sql("""
                ALTER TABLE public."Listings"
                DROP COLUMN IF EXISTS "Host";
            """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE TABLE "UserHostRoles" (
                    "HostId" uuid NOT NULL,
                    "RoleId" uuid NOT NULL,
                    "CoHostId" uuid,
                    "ListingId" uuid,
                    PRIMARY KEY ("HostId","RoleId","CoHostId","ListingId")
                );
            """);

            migrationBuilder.Sql("""
                ALTER TABLE public."Listings"
                ADD CONSTRAINT "FK_Listings_Users_Host"
                FOREIGN KEY ("Host")
                REFERENCES public."Users"("Id")
                ON DELETE RESTRICT;
            """);
        }

    }
}
