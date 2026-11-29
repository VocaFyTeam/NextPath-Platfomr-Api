using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;


namespace VocaFy.NextPath.Platform.Migrations
{
    public partial class AddMessagingResourceFilesAndTestDrafts : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "author_psychologist_id",
                table: "vocational_tests",
                type: "char(36)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "results_guide",
                table: "vocational_tests",
                type: "text",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "vocational_tests",
                type: "varchar(12)",
                maxLength: 12,
                nullable: false,
                defaultValue: "Published");

            migrationBuilder.AddColumn<string>(
                name: "content_type",
                table: "vocational_resources",
                type: "varchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "file_name",
                table: "vocational_resources",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "file_size_bytes",
                table: "vocational_resources",
                type: "bigint",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "student_id",
                table: "student_tasks",
                type: "char(36)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.Sql(
                "UPDATE `student_tasks` SET `student_id` = CONCAT('20000000-0000-0000-0000-', LPAD(`student_id`, 12, '0')) WHERE CHAR_LENGTH(`student_id`) < 36;");

            migrationBuilder.AlterColumn<Guid>(
                name: "student_id",
                table: "favorite_careers",
                type: "char(36)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.Sql(
                "UPDATE `favorite_careers` SET `student_id` = CONCAT('20000000-0000-0000-0000-', LPAD(`student_id`, 12, '0')) WHERE CHAR_LENGTH(`student_id`) < 36;");

            migrationBuilder.CreateTable(
                name: "conversations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    student_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    student_name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    student_avatar_url = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    psychologist_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    psychologist_name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    avatar_url = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    started_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_conversations", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "vocational_resource_files",
                columns: table => new
                {
                    resource_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    content = table.Column<byte[]>(type: "longblob", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_vocational_resource_files", x => x.resource_id);
                    table.ForeignKey(
                        name: "f_k_vocational_resource_files_vocational_resources_resource_id",
                        column: x => x.resource_id,
                        principalTable: "vocational_resources",
                        principalColumn: "resource_id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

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
                        name: "f_k_vocational_test_assignments_vocational_tests_vocational_test~",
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
                name: "i_x_vocational_test_assignments_student_id",
                table: "vocational_test_assignments",
                column: "student_id");

            migrationBuilder.CreateIndex(
                name: "i_x_vocational_test_assignments_vocational_test_id_student_id",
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
    }
}
