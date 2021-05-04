using Microsoft.EntityFrameworkCore.Migrations;

namespace BulkyBook.DataAccess.Migrations
{
    public partial class AlterDeliveryMethodProp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SelfPickup",
                table: "OrderHeaders");

            migrationBuilder.AddColumn<string>(
                name: "DeliveryMethod",
                table: "OrderHeaders",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveryMethod",
                table: "OrderHeaders");

            migrationBuilder.AddColumn<bool>(
                name: "SelfPickup",
                table: "OrderHeaders",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
