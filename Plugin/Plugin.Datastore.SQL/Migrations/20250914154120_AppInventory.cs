using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Plugin.Datastore.SQL.Migrations;

/// <inheritdoc />
public partial class AppInventory : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "inventory_management");

        migrationBuilder.CreateTable(
            name: "categories",
            schema: "inventory_management",
            columns: table => new
            {
                category_id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                description = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_categories", x => x.category_id);
            });

        migrationBuilder.CreateTable(
            name: "transactions",
            schema: "inventory_management",
            columns: table => new
            {
                transaction_id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                time_stamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                product_id = table.Column<int>(type: "integer", nullable: false),
                product_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                price = table.Column<double>(type: "numeric(18,2)", nullable: false),
                before_quantity = table.Column<int>(type: "integer", nullable: false),
                sold_quantity = table.Column<int>(type: "integer", nullable: false),
                cashier_name = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_transactions", x => x.transaction_id);
            });

        migrationBuilder.CreateTable(
            name: "products",
            schema: "inventory_management",
            columns: table => new
            {
                product_id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                category_id = table.Column<int>(type: "integer", nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                quantity = table.Column<int>(type: "integer", nullable: false),
                price = table.Column<double>(type: "numeric(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_products", x => x.product_id);
                table.ForeignKey(
                    name: "fk_products_categories_category_id",
                    column: x => x.category_id,
                    principalSchema: "inventory_management",
                    principalTable: "categories",
                    principalColumn: "category_id",
                    onDelete: ReferentialAction.Cascade);
            });

#pragma warning disable CA1861 // Avoid constant arrays as arguments
        migrationBuilder.InsertData(
            schema: "inventory_management",
            table: "categories",
            columns: new[] { "category_id", "description", "name" },
            values: new object[,]
            {
                { 1, "Beverage", "Beverage" },
                { 2, "Bakery", "Bakery" },
                { 3, "Meat", "Meat" }
            });
#pragma warning restore CA1861 // Avoid constant arrays as arguments

#pragma warning disable CA1861 // Avoid constant arrays as arguments
        migrationBuilder.InsertData(
            schema: "inventory_management",
            table: "products",
            columns: new[] { "product_id", "category_id", "name", "price", "quantity" },
            values: new object[,]
            {
                { 1, 1, "Iced Tea", 5000.0, 100 },
                { 2, 2, "Canada Dry", 2000.0, 100 },
                { 3, 3, "Whole Wheat Bread", 4000.0, 100 },
                { 4, 3, "White Bread", 5000.0, 100 }
            });
#pragma warning restore CA1861 // Avoid constant arrays as arguments

        migrationBuilder.CreateIndex(
            name: "ix_products_category_id",
            schema: "inventory_management",
            table: "products",
            column: "category_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "products",
            schema: "inventory_management");

        migrationBuilder.DropTable(
            name: "transactions",
            schema: "inventory_management");

        migrationBuilder.DropTable(
            name: "categories",
            schema: "inventory_management");
    }
}
