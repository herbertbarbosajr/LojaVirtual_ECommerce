using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace LojaVirtual_ECommerce.Infrastructure.Data.Migrations
{
    public partial class UpdateShoppingCartUserIdToGuid : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Primeiro, removemos a FK existente
            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCarts_Users_UserId",
                table: "ShoppingCarts");

            // Alteramos o tipo da coluna
            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "ShoppingCarts",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            // Recriamos a FK
            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCarts_Users_UserId",
                table: "ShoppingCarts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Não é possível reverter com segurança devido à perda potencial de dados
            throw new NotSupportedException("Rollback not supported. Data loss could occur.");
        }
    }
}