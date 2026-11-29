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
            // MySQL commits DDL statements immediately, so an earlier failed run of this migration (index name over
            // 64 characters) may have left part of these objects created. Every step only runs when its object is
            // missing, which makes the migration safe to apply both on a clean database and on a partially migrated
            // one, without dropping anything.
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS `np_add_assessment_versions`;");
            migrationBuilder.Sql(@"
CREATE PROCEDURE `np_add_assessment_versions`()
BEGIN
    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE()
                   AND TABLE_NAME = 'test_results' AND COLUMN_NAME = 'assessment_version_id') THEN
        ALTER TABLE `test_results` ADD `assessment_version_id` char(36) NULL;
    END IF;

    ALTER TABLE `test_questions` MODIFY `vocational_test_id` char(36) NULL;

    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE()
                   AND TABLE_NAME = 'test_questions' AND COLUMN_NAME = 'assessment_version_id') THEN
        ALTER TABLE `test_questions` ADD `assessment_version_id` char(36) NULL;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE()
                   AND TABLE_NAME = 'test_questions' AND COLUMN_NAME = 'blueprint_dimension') THEN
        ALTER TABLE `test_questions` ADD `blueprint_dimension` varchar(40) NULL;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE()
                   AND TABLE_NAME = 'test_questions' AND COLUMN_NAME = 'indicator') THEN
        ALTER TABLE `test_questions` ADD `indicator` varchar(80) NULL;
    END IF;

    CREATE TABLE IF NOT EXISTS `assessment_versions` (
        `id` char(36) NOT NULL,
        `vocational_test_id` char(36) NOT NULL,
        `student_id` char(36) NOT NULL,
        `test_version` varchar(10) NOT NULL,
        `source` varchar(15) NOT NULL,
        `blueprint_code` varchar(30) NOT NULL,
        `blueprint_version` varchar(30) NOT NULL,
        `prompt_version` varchar(30) NOT NULL,
        `model_id` varchar(60) NOT NULL,
        `fallback_reason` varchar(200) NULL,
        `generated_at` datetime(6) NOT NULL,
        PRIMARY KEY (`id`),
        CONSTRAINT `f_k_assessment_versions__vocational_test_vocational_test_id` FOREIGN KEY (`vocational_test_id`)
            REFERENCES `vocational_tests` (`id`) ON DELETE CASCADE
    ) CHARACTER SET utf8mb4;

    IF NOT EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = DATABASE()
                   AND TABLE_NAME = 'test_results' AND INDEX_NAME = 'i_x_test_results_assessment_version_id') THEN
        CREATE INDEX `i_x_test_results_assessment_version_id` ON `test_results` (`assessment_version_id`);
    END IF;
    IF NOT EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = DATABASE()
                   AND TABLE_NAME = 'test_questions' AND INDEX_NAME = 'i_x_test_questions_assessment_version_id') THEN
        CREATE INDEX `i_x_test_questions_assessment_version_id` ON `test_questions` (`assessment_version_id`);
    END IF;
    IF NOT EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = DATABASE()
                   AND TABLE_NAME = 'assessment_versions' AND INDEX_NAME = 'ix_assessment_versions_student_test_generated') THEN
        CREATE INDEX `ix_assessment_versions_student_test_generated`
            ON `assessment_versions` (`student_id`, `vocational_test_id`, `generated_at`);
    END IF;
    IF NOT EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA = DATABASE()
                   AND TABLE_NAME = 'assessment_versions' AND INDEX_NAME = 'i_x_assessment_versions_vocational_test_id') THEN
        CREATE INDEX `i_x_assessment_versions_vocational_test_id` ON `assessment_versions` (`vocational_test_id`);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM information_schema.TABLE_CONSTRAINTS WHERE TABLE_SCHEMA = DATABASE()
                   AND TABLE_NAME = 'test_questions' AND CONSTRAINT_NAME = 'f_k_test_questions_assessment_versions_assessment_version_id') THEN
        ALTER TABLE `test_questions` ADD CONSTRAINT `f_k_test_questions_assessment_versions_assessment_version_id`
            FOREIGN KEY (`assessment_version_id`) REFERENCES `assessment_versions` (`id`) ON DELETE CASCADE;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM information_schema.TABLE_CONSTRAINTS WHERE TABLE_SCHEMA = DATABASE()
                   AND TABLE_NAME = 'test_results' AND CONSTRAINT_NAME = 'f_k_test_results_assessment_versions_assessment_version_id') THEN
        ALTER TABLE `test_results` ADD CONSTRAINT `f_k_test_results_assessment_versions_assessment_version_id`
            FOREIGN KEY (`assessment_version_id`) REFERENCES `assessment_versions` (`id`);
    END IF;
END;");
            migrationBuilder.Sql("CALL `np_add_assessment_versions`();");
            migrationBuilder.Sql("DROP PROCEDURE `np_add_assessment_versions`;");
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
