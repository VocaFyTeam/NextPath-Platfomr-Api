using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VocaFy.NextPath.Platform.Migrations
{
    public partial class AddStudentPsychologistLinking : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "first_name",
                table: "users",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "last_name",
                table: "users",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "psychologists",
                type: "varchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "availability_note",
                table: "psychologists",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "max_students",
                table: "psychologists",
                type: "int",
                nullable: false,
                defaultValue: 10);

            migrationBuilder.AddColumn<bool>(
                name: "is_accepting_requests",
                table: "psychologists",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "link_version",
                table: "psychologists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "student_requests",
                columns: table => new
                {
                    student_request_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    student_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    psychologist_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    message = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    requested_at = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    responded_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    pending_student_key = table.Column<Guid>(type: "char(36)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_student_requests", x => x.student_request_id);
                    table.ForeignKey(
                        name: "fk_student_requests_psychologist",
                        column: x => x.psychologist_id,
                        principalTable: "psychologists",
                        principalColumn: "psychologist_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_student_requests_student",
                        column: x => x.student_id,
                        principalTable: "students",
                        principalColumn: "student_id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "psychologist_student_assignments",
                columns: table => new
                {
                    assignment_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    student_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    psychologist_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    origin_request_id = table.Column<Guid>(type: "char(36)", nullable: true),
                    status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    ended_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    ended_by = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    end_reason = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    active_student_key = table.Column<Guid>(type: "char(36)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_psychologist_student_assignments", x => x.assignment_id);
                    table.ForeignKey(
                        name: "fk_assignments_psychologist",
                        column: x => x.psychologist_id,
                        principalTable: "psychologists",
                        principalColumn: "psychologist_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_assignments_student",
                        column: x => x.student_id,
                        principalTable: "students",
                        principalColumn: "student_id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_student_requests_psychologist_status",
                table: "student_requests",
                columns: new[] { "psychologist_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_student_requests_student",
                table: "student_requests",
                column: "student_id");

            migrationBuilder.CreateIndex(
                name: "ux_student_requests_pending_student",
                table: "student_requests",
                column: "pending_student_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_assignments_psychologist_status",
                table: "psychologist_student_assignments",
                columns: new[] { "psychologist_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_assignments_student",
                table: "psychologist_student_assignments",
                column: "student_id");

            migrationBuilder.CreateIndex(
                name: "ux_assignments_active_student",
                table: "psychologist_student_assignments",
                column: "active_student_key",
                unique: true);

            // Links created with the old linking code become ACTIVE assignments (no origin request).
            migrationBuilder.Sql(@"
INSERT INTO psychologist_student_assignments
    (assignment_id, student_id, psychologist_id, origin_request_id, status, started_at, ended_at, ended_by,
     end_reason, active_student_key)
SELECT UUID(), s.student_id, p.psychologist_id, NULL, 'Active', UTC_TIMESTAMP(), NULL, NULL, '', s.student_id
FROM students s
INNER JOIN psychologists p ON p.unique_linking_code = s.linked_psychologist_code
WHERE s.linked_psychologist_code IS NOT NULL;");

            // Never leave a psychologist below the students they already had.
            migrationBuilder.Sql(@"
UPDATE psychologists p
INNER JOIN (
    SELECT psychologist_id, COUNT(*) AS active_count
    FROM psychologist_student_assignments
    WHERE status = 'Active'
    GROUP BY psychologist_id
) a ON a.psychologist_id = p.psychologist_id
SET p.max_students = GREATEST(p.max_students, a.active_count);");

            // Codes that did not match any psychologist are cleared (the field now mirrors the active assignment).
            migrationBuilder.Sql(@"
UPDATE students s
LEFT JOIN psychologists p ON p.unique_linking_code = s.linked_psychologist_code
SET s.linked_psychologist_code = NULL
WHERE s.linked_psychologist_code IS NOT NULL AND p.psychologist_id IS NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "psychologist_student_assignments");

            migrationBuilder.DropTable(
                name: "student_requests");

            migrationBuilder.DropColumn(
                name: "first_name",
                table: "users");

            migrationBuilder.DropColumn(
                name: "last_name",
                table: "users");

            migrationBuilder.DropColumn(
                name: "description",
                table: "psychologists");

            migrationBuilder.DropColumn(
                name: "availability_note",
                table: "psychologists");

            migrationBuilder.DropColumn(
                name: "max_students",
                table: "psychologists");

            migrationBuilder.DropColumn(
                name: "is_accepting_requests",
                table: "psychologists");

            migrationBuilder.DropColumn(
                name: "link_version",
                table: "psychologists");
        }
    }
}
