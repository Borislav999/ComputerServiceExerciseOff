using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComputerServiceExerciseOff.Migrations
{
    /// <inheritdoc />
    public partial class MakeCustomerPhoneOptional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReportedTime",
                table: "RepairOrders",
                newName: "CreatedOn");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Customers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.CreateIndex(
                name: "IX_RepairTasks_RepairOrderId",
                table: "RepairTasks",
                column: "RepairOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairOrders_DeviceId",
                table: "RepairOrders",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_Devices_CustomerId",
                table: "Devices",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_Customers_CustomerId",
                table: "Devices",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairOrders_Devices_DeviceId",
                table: "RepairOrders",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairTasks_RepairOrders_RepairOrderId",
                table: "RepairTasks",
                column: "RepairOrderId",
                principalTable: "RepairOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Devices_Customers_CustomerId",
                table: "Devices");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairOrders_Devices_DeviceId",
                table: "RepairOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairTasks_RepairOrders_RepairOrderId",
                table: "RepairTasks");

            migrationBuilder.DropIndex(
                name: "IX_RepairTasks_RepairOrderId",
                table: "RepairTasks");

            migrationBuilder.DropIndex(
                name: "IX_RepairOrders_DeviceId",
                table: "RepairOrders");

            migrationBuilder.DropIndex(
                name: "IX_Devices_CustomerId",
                table: "Devices");

            migrationBuilder.RenameColumn(
                name: "CreatedOn",
                table: "RepairOrders",
                newName: "ReportedTime");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Customers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);
        }
    }
}
