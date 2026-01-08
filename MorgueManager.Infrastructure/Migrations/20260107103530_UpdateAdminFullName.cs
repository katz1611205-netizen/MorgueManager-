using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MorgueManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAdminFullName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportHistories_Users_CreatedByUserId",
                table: "ReportHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_ReportTemplates_Users_CreatedByUserId",
                table: "ReportTemplates");

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduledReports_Users_CreatedByUserId",
                table: "ScheduledReports");

            migrationBuilder.DropIndex(
                name: "IX_Corpses_StorageId",
                table: "Corpses");

            migrationBuilder.AlterColumn<string>(
                name: "CauseOfDeath",
                table: "Corpses",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "Shifts",
                keyColumn: "ShiftId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 401, DateTimeKind.Local).AddTicks(3968));

            migrationBuilder.UpdateData(
                table: "Shifts",
                keyColumn: "ShiftId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 401, DateTimeKind.Local).AddTicks(3972));

            migrationBuilder.UpdateData(
                table: "Shifts",
                keyColumn: "ShiftId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 401, DateTimeKind.Local).AddTicks(3974));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1457));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1461));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1464));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1466));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1467));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1471));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1472));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1474));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1476));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1480));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1483));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1486));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1488));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1489));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1491));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1493));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1494));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1501));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1503));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1505));

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1382));

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1385));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "FullName" },
                values: new object[] { new DateTime(2026, 1, 7, 17, 35, 29, 402, DateTimeKind.Local).AddTicks(1358), "Admin" });

            migrationBuilder.CreateIndex(
                name: "IX_Storages_State",
                table: "Storages",
                column: "State");

            migrationBuilder.CreateIndex(
                name: "IX_Storages_Zone",
                table: "Storages",
                column: "Zone");

            migrationBuilder.CreateIndex(
                name: "IX_Storages_Zone_State",
                table: "Storages",
                columns: new[] { "Zone", "State" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceLogs_EndDate",
                table: "MaintenanceLogs",
                column: "EndDate",
                filter: "[EndDate] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceLogs_StartDate",
                table: "MaintenanceLogs",
                column: "StartDate");

            migrationBuilder.CreateIndex(
                name: "IX_Corpses_CauseOfDeath",
                table: "Corpses",
                column: "CauseOfDeath",
                filter: "[CauseOfDeath] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Corpses_HandoverTime",
                table: "Corpses",
                column: "HandoverTime",
                filter: "[HandoverTime] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Corpses_ReceptionTime",
                table: "Corpses",
                column: "ReceptionTime");

            migrationBuilder.CreateIndex(
                name: "IX_Corpses_Status_ReceptionTime",
                table: "Corpses",
                columns: new[] { "Status", "ReceptionTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Corpses_StorageId",
                table: "Corpses",
                column: "StorageId",
                filter: "[StorageId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportHistories_Users_CreatedByUserId",
                table: "ReportHistories",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReportTemplates_Users_CreatedByUserId",
                table: "ReportTemplates",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduledReports_Users_CreatedByUserId",
                table: "ScheduledReports",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportHistories_Users_CreatedByUserId",
                table: "ReportHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_ReportTemplates_Users_CreatedByUserId",
                table: "ReportTemplates");

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduledReports_Users_CreatedByUserId",
                table: "ScheduledReports");

            migrationBuilder.DropIndex(
                name: "IX_Storages_State",
                table: "Storages");

            migrationBuilder.DropIndex(
                name: "IX_Storages_Zone",
                table: "Storages");

            migrationBuilder.DropIndex(
                name: "IX_Storages_Zone_State",
                table: "Storages");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceLogs_EndDate",
                table: "MaintenanceLogs");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceLogs_StartDate",
                table: "MaintenanceLogs");

            migrationBuilder.DropIndex(
                name: "IX_Corpses_CauseOfDeath",
                table: "Corpses");

            migrationBuilder.DropIndex(
                name: "IX_Corpses_HandoverTime",
                table: "Corpses");

            migrationBuilder.DropIndex(
                name: "IX_Corpses_ReceptionTime",
                table: "Corpses");

            migrationBuilder.DropIndex(
                name: "IX_Corpses_Status_ReceptionTime",
                table: "Corpses");

            migrationBuilder.DropIndex(
                name: "IX_Corpses_StorageId",
                table: "Corpses");

            migrationBuilder.AlterColumn<string>(
                name: "CauseOfDeath",
                table: "Corpses",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.UpdateData(
                table: "Shifts",
                keyColumn: "ShiftId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 760, DateTimeKind.Local).AddTicks(8148));

            migrationBuilder.UpdateData(
                table: "Shifts",
                keyColumn: "ShiftId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 760, DateTimeKind.Local).AddTicks(8151));

            migrationBuilder.UpdateData(
                table: "Shifts",
                keyColumn: "ShiftId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 760, DateTimeKind.Local).AddTicks(8153));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5567));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5572));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5574));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5576));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5578));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5581));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5583));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5584));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5586));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5590));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5594));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5596));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5598));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5599));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5601));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5603));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5604));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5606));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5608));

            migrationBuilder.UpdateData(
                table: "Storages",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5610));

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5475));

            migrationBuilder.UpdateData(
                table: "SystemConfigs",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5477));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "FullName" },
                values: new object[] { new DateTime(2026, 1, 7, 8, 58, 59, 761, DateTimeKind.Local).AddTicks(5447), "System Admin" });

            migrationBuilder.CreateIndex(
                name: "IX_Corpses_StorageId",
                table: "Corpses",
                column: "StorageId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportHistories_Users_CreatedByUserId",
                table: "ReportHistories",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReportTemplates_Users_CreatedByUserId",
                table: "ReportTemplates",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduledReports_Users_CreatedByUserId",
                table: "ScheduledReports",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
