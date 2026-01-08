using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MorgueManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDeadlineDaysToStorage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeadlineDays",
                table: "Storages",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3662), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3666), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3668), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3670), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3672), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3674), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3676), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3677), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3679), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3683), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3687), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3689), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3691), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3692), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3694), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3696), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3697), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3700), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3701), null });

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedDate", "DeadlineDays" },
                values: new object[] { new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3703), null });

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3587));

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3590));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 25, 19, 7, 59, 534, DateTimeKind.Local).AddTicks(3503));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeadlineDays",
                table: "Storages");

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2381));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2386));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2388));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2390));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2391));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2395));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2397));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2406));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2408));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2417));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2421));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2422));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2424));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2425));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2427));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2428));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2430));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2433));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2434));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2437));

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2311));

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2314));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 22, 23, 39, 56, 346, DateTimeKind.Local).AddTicks(2233));
        }
    }
}
