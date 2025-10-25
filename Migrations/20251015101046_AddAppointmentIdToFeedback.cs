using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MediCare.Migrations
{
    /// <inheritdoc />
    public partial class AddAppointmentIdToFeedback : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AppointmentID",
                table: "Feedback",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Feedback_AppointmentID",
                table: "Feedback",
                column: "AppointmentID");

            migrationBuilder.AddForeignKey(
                name: "FK_Feedback_Appointments_AppointmentID",
                table: "Feedback",
                column: "AppointmentID",
                principalTable: "Appointments",
                principalColumn: "AppointmentID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Feedback_Appointments_AppointmentID",
                table: "Feedback");

            migrationBuilder.DropIndex(
                name: "IX_Feedback_AppointmentID",
                table: "Feedback");

            migrationBuilder.DropColumn(
                name: "AppointmentID",
                table: "Feedback");
        }
    }
}
