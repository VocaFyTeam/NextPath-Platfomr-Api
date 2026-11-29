using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VocaFy.NextPath.Platform.Migrations
{
    /// <inheritdoc />
    public partial class AddAssessmentVersions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "assessment_version_id",
                table: "test_results",
                type: "char(36)",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "vocational_test_id",
                table: "test_questions",
                type: "char(36)",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "char(36)");

            migrationBuilder.AddColumn<Guid>(
                name: "assessment_version_id",
                table: "test_questions",
                type: "char(36)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "blueprint_dimension",
                table: "test_questions",
                type: "varchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "indicator",
                table: "test_questions",
                type: "varchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "assessment_versions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    vocational_test_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    student_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    test_version = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    source = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                    blueprint_code = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    blueprint_version = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    prompt_version = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    model_id = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false),
                    fallback_reason = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    generated_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_assessment_versions", x => x.id);
                    table.ForeignKey(
                        name: "f_k_assessment_versions__vocational_test_vocational_test_id",
                        column: x => x.vocational_test_id,
                        principalTable: "vocational_tests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "i_x_test_results_assessment_version_id",
                table: "test_results",
                column: "assessment_version_id");

            migrationBuilder.CreateIndex(
                name: "i_x_test_questions_assessment_version_id",
                table: "test_questions",
                column: "assessment_version_id");

            migrationBuilder.CreateIndex(
                name: "i_x_assessment_versions_student_id_vocational_test_id_generated_~",
                table: "assessment_versions",
                columns: new[] { "student_id", "vocational_test_id", "generated_at" });

            migrationBuilder.CreateIndex(
                name: "i_x_assessment_versions_vocational_test_id",
                table: "assessment_versions",
                column: "vocational_test_id");

            migrationBuilder.AddForeignKey(
                name: "f_k_test_questions_assessment_versions_assessment_version_id",
                table: "test_questions",
                column: "assessment_version_id",
                principalTable: "assessment_versions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "f_k_test_results_assessment_versions_assessment_version_id",
                table: "test_results",
                column: "assessment_version_id",
                principalTable: "assessment_versions",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "f_k_test_questions_assessment_versions_assessment_version_id",
                table: "test_questions");

            migrationBuilder.DropForeignKey(
                name: "f_k_test_results_assessment_versions_assessment_version_id",
                table: "test_results");

            migrationBuilder.DropTable(
                name: "assessment_versions");

            migrationBuilder.DropIndex(
                name: "i_x_test_results_assessment_version_id",
                table: "test_results");

            migrationBuilder.DropIndex(
                name: "i_x_test_questions_assessment_version_id",
                table: "test_questions");

            migrationBuilder.DropColumn(
                name: "assessment_version_id",
                table: "test_results");

            migrationBuilder.DropColumn(
                name: "assessment_version_id",
                table: "test_questions");

            migrationBuilder.DropColumn(
                name: "blueprint_dimension",
                table: "test_questions");

            migrationBuilder.DropColumn(
                name: "indicator",
                table: "test_questions");

            migrationBuilder.AlterColumn<Guid>(
                name: "vocational_test_id",
                table: "test_questions",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true);
        }
    }
}
