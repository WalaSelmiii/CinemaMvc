using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CinemaMvc.Migrations.RentalDb
{
    /// <inheritdoc />
    public partial class Tp3RentalSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "rental",
                table: "Customers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "rental",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MembershipTypeId",
                schema: "rental",
                table: "Customers",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "MembershipTypes",
                schema: "rental",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DiscountPercent = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembershipTypes", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "rental",
                table: "MembershipTypes",
                columns: new[] { "Id", "DiscountPercent", "Name" },
                values: new object[,]
                {
                    { 1, 0, "Standard" },
                    { 2, 10, "Premium" },
                    { 3, 20, "Gold" }
                });

            migrationBuilder.Sql(
                """
                SET IDENTITY_INSERT [rental].[Customers] ON;

                IF NOT EXISTS (SELECT 1 FROM [rental].[Customers] WHERE [Id] = 1)
                    INSERT INTO [rental].[Customers] ([Id], [Email], [MembershipTypeId], [Name])
                    VALUES (1, N'amal@example.com', 2, N'Amal Ben Salah');

                IF NOT EXISTS (SELECT 1 FROM [rental].[Customers] WHERE [Id] = 2)
                    INSERT INTO [rental].[Customers] ([Id], [Email], [MembershipTypeId], [Name])
                    VALUES (2, N'youssef@example.com', 1, N'Youssef Trabelsi');

                SET IDENTITY_INSERT [rental].[Customers] OFF;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_MembershipTypeId",
                schema: "rental",
                table: "Customers",
                column: "MembershipTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_MembershipTypes_MembershipTypeId",
                schema: "rental",
                table: "Customers",
                column: "MembershipTypeId",
                principalSchema: "rental",
                principalTable: "MembershipTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_MembershipTypes_MembershipTypeId",
                schema: "rental",
                table: "Customers");

            migrationBuilder.DropTable(
                name: "MembershipTypes",
                schema: "rental");

            migrationBuilder.DropIndex(
                name: "IX_Customers_MembershipTypeId",
                schema: "rental",
                table: "Customers");

            migrationBuilder.Sql(
                """
                DELETE FROM [rental].[Customers]
                WHERE [Id] = 1 AND [Email] = N'amal@example.com' AND [Name] = N'Amal Ben Salah';

                DELETE FROM [rental].[Customers]
                WHERE [Id] = 2 AND [Email] = N'youssef@example.com' AND [Name] = N'Youssef Trabelsi';
                """);

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "rental",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "MembershipTypeId",
                schema: "rental",
                table: "Customers");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "rental",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }
    }
}
