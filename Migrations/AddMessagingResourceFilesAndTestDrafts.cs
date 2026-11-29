using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;


namespace VocaFy.NextPath.Platform.Migrations
{
    public partial class AddMessagingResourceFilesAndTestDrafts : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            AddColumnIfMissing(migrationBuilder, "vocational_tests", "author_psychologist_id", "char(36) NULL");
            AddColumnIfMissing(migrationBuilder, "vocational_tests", "results_guide", "text NOT NULL");
            AddColumnIfMissing(migrationBuilder, "vocational_tests", "status", "varchar(12) NOT NULL DEFAULT 'Published'");
            AddColumnIfMissing(migrationBuilder, "vocational_resources", "content_type", "varchar(150) NULL");
            AddColumnIfMissing(migrationBuilder, "vocational_resources", "file_name", "varchar(255) NULL");
            AddColumnIfMissing(migrationBuilder, "vocational_resources", "file_size_bytes", "bigint NULL");

            foreach (var table in new[] { "student_tasks", "favorite_careers" })
            {
                migrationBuilder.Sql($"ALTER TABLE `{table}` MODIFY `student_id` char(36) NOT NULL;");
                migrationBuilder.Sql(
                    $"UPDATE `{table}` SET `student_id` = CONCAT('20000000-0000-0000-0000-', LPAD(`student_id`, 12, '0')) WHERE CHAR_LENGTH(`student_id`) < 36;");
            }

            migrationBuilder.Sql(
                "CREATE TABLE IF NOT EXISTS `conversations` (" +
                "`id` char(36) NOT NULL, `student_id` char(36) NOT NULL, `student_name` varchar(150) NOT NULL, " +
                "`student_avatar_url` varchar(500) NULL, `psychologist_id` char(36) NOT NULL, " +
                "`psychologist_name` varchar(150) NOT NULL, `avatar_url` varchar(500) NULL, `started_at` datetime(6) NOT NULL, " +
                "PRIMARY KEY (`id`)) CHARACTER SET=utf8mb4;");

            migrationBuilder.Sql(
                "CREATE TABLE IF NOT EXISTS `vocational_resource_files` (" +
                "`resource_id` char(36) NOT NULL, `content` longblob NOT NULL, PRIMARY KEY (`resource_id`), " +
                "CONSTRAINT `f_k_vocational_resource_files_vocational_resources_resource_id` FOREIGN KEY (`resource_id`) " +
                "REFERENCES `vocational_resources` (`resource_id`) ON DELETE CASCADE) CHARACTER SET=utf8mb4;");

            migrationBuilder.CreateTable(
                name: "vocational_test_assignments",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    student_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    assigned_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    vocational_test_id = table.Column<Guid>(type: "char(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_vocational_test_assignments", x => x.id);
                    table.ForeignKey(
                        name: "fk_test_assignments_test",
                        column: x => x.vocational_test_id,
                        principalTable: "vocational_tests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "messages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    conversation_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    sender_role = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    text = table.Column<string>(type: "varchar(4000)", maxLength: 4000, nullable: false),
                    attachment = table.Column<string>(type: "text", nullable: true),
                    sent_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    read = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_messages", x => x.id);
                    table.ForeignKey(
                        name: "f_k_messages_conversations_conversation_id",
                        column: x => x.conversation_id,
                        principalTable: "conversations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "i_x_vocational_tests_author_psychologist_id",
                table: "vocational_tests",
                column: "author_psychologist_id");

            migrationBuilder.CreateIndex(
                name: "i_x_conversations_psychologist_id",
                table: "conversations",
                column: "psychologist_id");

            migrationBuilder.CreateIndex(
                name: "i_x_conversations_student_id_psychologist_id",
                table: "conversations",
                columns: new[] { "student_id", "psychologist_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "i_x_messages_conversation_id_sent_at",
                table: "messages",
                columns: new[] { "conversation_id", "sent_at" });

            migrationBuilder.CreateIndex(
                name: "ix_test_assignments_student",
                table: "vocational_test_assignments",
                column: "student_id");

            migrationBuilder.CreateIndex(
                name: "ux_test_assignments_test_student",
                table: "vocational_test_assignments",
                columns: new[] { "vocational_test_id", "student_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "messages");

            migrationBuilder.DropTable(
                name: "vocational_resource_files");

            migrationBuilder.DropTable(
                name: "vocational_test_assignments");

            migrationBuilder.DropTable(
                name: "conversations");

            migrationBuilder.DropIndex(
                name: "i_x_vocational_tests_author_psychologist_id",
                table: "vocational_tests");

            migrationBuilder.DropColumn(
                name: "author_psychologist_id",
                table: "vocational_tests");

            migrationBuilder.DropColumn(
                name: "results_guide",
                table: "vocational_tests");

            migrationBuilder.DropColumn(
                name: "status",
                table: "vocational_tests");

            migrationBuilder.DropColumn(
                name: "content_type",
                table: "vocational_resources");

            migrationBuilder.DropColumn(
                name: "file_name",
                table: "vocational_resources");

            migrationBuilder.DropColumn(
                name: "file_size_bytes",
                table: "vocational_resources");

            migrationBuilder.Sql(
                "UPDATE `student_tasks` SET `student_id` = CAST(RIGHT(`student_id`, 12) AS UNSIGNED);");

            migrationBuilder.AlterColumn<int>(
                name: "student_id",
                table: "student_tasks",
                type: "int",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)");

            migrationBuilder.Sql(
                "UPDATE `favorite_careers` SET `student_id` = CAST(RIGHT(`student_id`, 12) AS UNSIGNED);");

            migrationBuilder.AlterColumn<int>(
                name: "student_id",
                table: "favorite_careers",
                type: "int",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)");
        }

        private static void AddColumnIfMissing(MigrationBuilder migrationBuilder, string table, string column,
            string definition)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS `nextpath_add_column_if_missing`;");
            migrationBuilder.Sql(
                "CREATE PROCEDURE `nextpath_add_column_if_missing`() BEGIN " +
                "IF NOT EXISTS (SELECT 1 FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() " +
                $"AND TABLE_NAME = '{table}' AND COLUMN_NAME = '{column}') THEN " +
                $"ALTER TABLE `{table}` ADD `{column}` {definition}; END IF; END;");
            migrationBuilder.Sql("CALL `nextpath_add_column_if_missing`();");
            migrationBuilder.Sql("DROP PROCEDURE `nextpath_add_column_if_missing`;");
        }
    }
}
