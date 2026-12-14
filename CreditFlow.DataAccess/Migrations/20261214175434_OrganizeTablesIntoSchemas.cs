using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CreditFlow.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class OrganizeTablesIntoSchemas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "crm");

            migrationBuilder.EnsureSchema(
                name: "billing");

            migrationBuilder.EnsureSchema(
                name: "lending");

            migrationBuilder.EnsureSchema(
                name: "auth");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "Users",
                newSchema: "auth");

            migrationBuilder.RenameTable(
                name: "Roles",
                newName: "Roles",
                newSchema: "auth");

            migrationBuilder.RenameTable(
                name: "Payments",
                newName: "Payments",
                newSchema: "billing");

            migrationBuilder.RenameTable(
                name: "PaymentAllocations",
                newName: "PaymentAllocations",
                newSchema: "billing");

            migrationBuilder.RenameTable(
                name: "Loans",
                newName: "Loans",
                newSchema: "lending");

            migrationBuilder.RenameTable(
                name: "Installments",
                newName: "Installments",
                newSchema: "lending");

            migrationBuilder.RenameTable(
                name: "CollectionActions",
                newName: "CollectionActions",
                newSchema: "billing");

            migrationBuilder.RenameTable(
                name: "Clients",
                newName: "Clients",
                newSchema: "crm");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Users",
                schema: "auth",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "Roles",
                schema: "auth",
                newName: "Roles");

            migrationBuilder.RenameTable(
                name: "Payments",
                schema: "billing",
                newName: "Payments");

            migrationBuilder.RenameTable(
                name: "PaymentAllocations",
                schema: "billing",
                newName: "PaymentAllocations");

            migrationBuilder.RenameTable(
                name: "Loans",
                schema: "lending",
                newName: "Loans");

            migrationBuilder.RenameTable(
                name: "Installments",
                schema: "lending",
                newName: "Installments");

            migrationBuilder.RenameTable(
                name: "CollectionActions",
                schema: "billing",
                newName: "CollectionActions");

            migrationBuilder.RenameTable(
                name: "Clients",
                schema: "crm",
                newName: "Clients");
        }
    }
}
