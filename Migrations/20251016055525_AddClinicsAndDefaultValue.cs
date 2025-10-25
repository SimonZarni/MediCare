using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MediCare.Migrations
{
    public partial class AddClinicsAndDefaultValue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // First, create the Clinics table as usual.
            migrationBuilder.CreateTable(
                name: "Clinics",
                columns: table => new
                {
                    ClinicID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clinics", x => x.ClinicID);
                });

            // 🎯 STEP A: Manually insert a default clinic for existing doctors to use.
            migrationBuilder.Sql("INSERT INTO Clinics (Name, Address) VALUES ('Unassigned Clinic', 'N/A');");

            // Then, add the ClinicID column to the Doctors table.
            migrationBuilder.AddColumn<int>(
                name: "ClinicID",
                table: "Doctors",
                type: "int",
                nullable: false,
                // 🎯 STEP B: Provide '1' as the default value for all existing rows.
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_ClinicID",
                table: "Doctors",
                column: "ClinicID");

            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_Clinics_ClinicID",
                table: "Doctors",
                column: "ClinicID",
                principalTable: "Clinics",
                principalColumn: "ClinicID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // This is the reverse operation for undoing the migration.
            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_Clinics_ClinicID",
                table: "Doctors");

            migrationBuilder.DropTable(
                name: "Clinics");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_ClinicID",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "ClinicID",
                table: "Doctors");
        }
    }
}