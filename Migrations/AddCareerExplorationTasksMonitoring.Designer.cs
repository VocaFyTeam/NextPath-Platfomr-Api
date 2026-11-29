using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using VocaFy.NextPath.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

#nullable disable

namespace VocaFy.NextPath.Platform.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20261127185959_AddCareerExplorationTasksMonitoring")]
    partial class AddCareerExplorationTasksMonitoring
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.14")
                .HasAnnotation("Relational:MaxIdentifierLength", 64);

            modelBuilder.Entity("VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates.TestResult", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("char(36)")
                        .HasColumnName("id");

                    b.Property<DateTime?>("CompletedAt")
                        .HasColumnType("datetime(6)")
                        .HasColumnName("completed_at");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(15)
                        .HasColumnType("varchar(15)")
                        .HasColumnName("status");

                    b.Property<Guid>("StudentId")
                        .HasColumnType("char(36)")
                        .HasColumnName("student_id");

                    b.Property<string>("Summary")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("varchar(120)")
                        .HasColumnName("summary");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.Property<string>("Version")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("varchar(10)")
                        .HasColumnName("version");

                    b.Property<Guid>("VocationalTestId")
                        .HasColumnType("char(36)")
                        .HasColumnName("vocational_test_id");

                    b.HasKey("Id")
                        .HasName("p_k_test_results");

                    b.HasIndex("VocationalTestId")
                        .HasDatabaseName("i_x_test_results_vocational_test_id");

                    b.ToTable("test_results");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates.VocationalTest", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("char(36)")
                        .HasColumnName("id");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("varchar(500)")
                        .HasColumnName("description");

                    b.Property<int>("DurationMinutes")
                        .HasColumnType("int")
                        .HasColumnName("duration_minutes");

                    b.Property<bool>("Featured")
                        .HasColumnType("tinyint(1)")
                        .HasColumnName("featured");

                    b.Property<string>("Headline")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("varchar(120)")
                        .HasColumnName("headline");

                    b.Property<string>("Instructions")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("varchar(500)")
                        .HasColumnName("instructions");

                    b.Property<int>("Order")
                        .HasColumnType("int")
                        .HasColumnName("order");

                    b.Property<string>("ShortName")
                        .IsRequired()
                        .HasMaxLength(60)
                        .HasColumnType("varchar(60)")
                        .HasColumnName("short_name");

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("varchar(100)")
                        .HasColumnName("title");

                    b.Property<string>("Type")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("varchar(10)")
                        .HasColumnName("type");

                    b.Property<string>("Version")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("varchar(10)")
                        .HasColumnName("version");

                    b.HasKey("Id")
                        .HasName("p_k_vocational_tests");

                    b.ToTable("vocational_tests");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Assessments.Domain.Model.Entities.TestQuestion", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("char(36)")
                        .HasColumnName("id");

                    b.Property<string>("Area")
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("area");

                    b.Property<int>("Order")
                        .HasColumnType("int")
                        .HasColumnName("order");

                    b.Property<string>("Placeholder")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("varchar(200)")
                        .HasColumnName("placeholder");

                    b.Property<string>("Text")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("varchar(500)")
                        .HasColumnName("text");

                    b.Property<string>("Type")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("varchar(10)")
                        .HasColumnName("type");

                    b.Property<Guid>("VocationalTestId")
                        .HasColumnType("char(36)")
                        .HasColumnName("vocational_test_id");

                    b.HasKey("Id")
                        .HasName("p_k_test_questions");

                    b.HasIndex("VocationalTestId")
                        .HasDatabaseName("i_x_test_questions_vocational_test_id");

                    b.ToTable("test_questions");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.CareerExploration.Domain.Model.Aggregates.Career", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<string>("Area")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("varchar(100)")
                        .HasColumnName("area");

                    b.Property<string>("AverageSalary")
                        .IsRequired()
                        .HasColumnType("json")
                        .HasColumnName("average_salary");

                    b.Property<int>("BaseCompatibility")
                        .HasColumnType("int")
                        .HasColumnName("base_compatibility");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<string>("DemandLevel")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("varchar(30)")
                        .HasColumnName("demand_level");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasMaxLength(2000)
                        .HasColumnType("varchar(2000)")
                        .HasColumnName("description");

                    b.Property<string>("DurationLabel")
                        .IsRequired()
                        .HasMaxLength(60)
                        .HasColumnType("varchar(60)")
                        .HasColumnName("duration_label");

                    b.Property<int>("DurationYears")
                        .HasColumnType("int")
                        .HasColumnName("duration_years");

                    b.Property<string>("Emoji")
                        .IsRequired()
                        .HasMaxLength(16)
                        .HasColumnType("varchar(16)")
                        .HasColumnName("emoji");

                    b.Property<int>("EmployabilityRate")
                        .HasColumnType("int")
                        .HasColumnName("employability_rate");

                    b.Property<string>("FieldOfWork")
                        .IsRequired()
                        .HasColumnType("json")
                        .HasColumnName("field_of_work");

                    b.Property<string>("ImageUrl")
                        .IsRequired()
                        .HasMaxLength(300)
                        .HasColumnType("varchar(300)")
                        .HasColumnName("image_url");

                    b.Property<string>("MainField")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("varchar(200)")
                        .HasColumnName("main_field");

                    b.Property<string>("Modality")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("varchar(50)")
                        .HasColumnName("modality");

                    b.Property<string>("ModalityDetail")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("varchar(100)")
                        .HasColumnName("modality_detail");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("varchar(120)")
                        .HasColumnName("name");

                    b.Property<string>("Profile")
                        .IsRequired()
                        .HasColumnType("json")
                        .HasColumnName("profile");

                    b.Property<string>("Projection")
                        .IsRequired()
                        .HasColumnType("json")
                        .HasColumnName("projection");

                    b.Property<string>("Recommendations")
                        .IsRequired()
                        .HasColumnType("json")
                        .HasColumnName("recommendations");

                    b.Property<string>("SalaryRange")
                        .IsRequired()
                        .HasColumnType("json")
                        .HasColumnName("salary_range");

                    b.Property<int>("Semesters")
                        .HasColumnType("int")
                        .HasColumnName("semesters");

                    b.Property<string>("ShortDescription")
                        .IsRequired()
                        .HasMaxLength(300)
                        .HasColumnType("varchar(300)")
                        .HasColumnName("short_description");

                    b.Property<string>("Skills")
                        .IsRequired()
                        .HasColumnType("json")
                        .HasColumnName("skills");

                    b.Property<string>("Universities")
                        .IsRequired()
                        .HasColumnType("json")
                        .HasColumnName("universities");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_careers");

                    b.HasIndex("Area")
                        .HasDatabaseName("i_x_careers_area");

                    b.HasIndex("Name")
                        .IsUnique()
                        .HasDatabaseName("i_x_careers_name");

                    b.ToTable("careers");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.CareerExploration.Domain.Model.Aggregates.FavoriteCareer", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<int>("CareerId")
                        .HasColumnType("int")
                        .HasColumnName("career_id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<int>("StudentId")
                        .HasColumnType("int")
                        .HasColumnName("student_id");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_favorite_careers");

                    b.HasIndex("CareerId")
                        .HasDatabaseName("i_x_favorite_careers_career_id");

                    b.HasIndex("StudentId", "CareerId")
                        .IsUnique()
                        .HasDatabaseName("i_x_favorite_careers_student_id_career_id");

                    b.ToTable("favorite_careers");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Community.Domain.Model.Aggregates.Comment", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("char(36)")
                        .HasColumnName("id");

                    b.Property<string>("AuthorName")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("varchar(80)")
                        .HasColumnName("author_name");

                    b.Property<string>("Content")
                        .IsRequired()
                        .HasMaxLength(1000)
                        .HasColumnType("varchar(1000)")
                        .HasColumnName("content");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<Guid>("ForumThreadId")
                        .HasColumnType("char(36)")
                        .HasColumnName("forum_thread_id");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_comments");

                    b.HasIndex("ForumThreadId")
                        .HasDatabaseName("i_x_comments_forum_thread_id");

                    b.ToTable("comments");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Community.Domain.Model.Aggregates.ForumThread", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("char(36)")
                        .HasColumnName("id");

                    b.Property<Guid>("AuthorId")
                        .HasColumnType("char(36)")
                        .HasColumnName("author_id");

                    b.Property<string>("AuthorName")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("varchar(80)")
                        .HasColumnName("author_name");

                    b.Property<int>("CommentsCount")
                        .HasColumnType("int")
                        .HasColumnName("comments_count");

                    b.Property<Guid>("CommunityId")
                        .HasColumnType("char(36)")
                        .HasColumnName("community_id");

                    b.Property<string>("Content")
                        .IsRequired()
                        .HasMaxLength(2000)
                        .HasColumnType("varchar(2000)")
                        .HasColumnName("content");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<bool>("IsReported")
                        .HasColumnType("tinyint(1)")
                        .HasColumnName("is_reported");

                    b.Property<int>("LikesCount")
                        .HasColumnType("int")
                        .HasColumnName("likes_count");

                    b.Property<string>("ReportReason")
                        .IsRequired()
                        .HasMaxLength(300)
                        .HasColumnType("varchar(300)")
                        .HasColumnName("report_reason");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_forum_threads");

                    b.HasIndex("CommunityId")
                        .HasDatabaseName("i_x_forum_threads_community_id");

                    b.ToTable("forum_threads");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Community.Domain.Model.Aggregates.InterestCommunity", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("char(36)")
                        .HasColumnName("id");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasMaxLength(300)
                        .HasColumnType("varchar(300)")
                        .HasColumnName("description");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("varchar(80)")
                        .HasColumnName("name");

                    b.HasKey("Id")
                        .HasName("p_k_interest_communities");

                    b.HasIndex("Name")
                        .IsUnique()
                        .HasDatabaseName("i_x_interest_communities_name");

                    b.ToTable("interest_communities");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates.Session", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("char(36)")
                        .HasColumnName("session_id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<int>("DurationMinutes")
                        .HasColumnType("int")
                        .HasColumnName("duration_minutes");

                    b.Property<string>("MeetLink")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("varchar(255)")
                        .HasColumnName("meet_link");

                    b.Property<string>("Notes")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("notes");

                    b.Property<Guid>("PsychologistId")
                        .HasColumnType("char(36)")
                        .HasColumnName("psychologist_id");

                    b.Property<DateTime>("ScheduledDateTime")
                        .HasColumnType("datetime(6)")
                        .HasColumnName("scheduled_date_time");

                    b.Property<string>("SessionType")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("session_type");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("varchar(150)")
                        .HasColumnName("title");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k__session");

                    b.HasIndex("PsychologistId")
                        .HasDatabaseName("i_x__session_psychologist_id");

                    b.HasIndex("ScheduledDateTime")
                        .HasDatabaseName("i_x__session_scheduled_date_time");

                    b.ToTable("sessions");

                    b.HasDiscriminator<string>("SessionType").HasValue("Session");

                    b.UseTphMappingStrategy();
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates.PasswordResetToken", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("char(36)")
                        .HasColumnName("token_id");

                    b.Property<DateTimeOffset>("ExpirationDate")
                        .HasColumnType("datetime")
                        .HasColumnName("expiration_date");

                    b.Property<bool>("IsUsed")
                        .HasColumnType("tinyint(1)")
                        .HasColumnName("is_used");

                    b.Property<string>("Token")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("varchar(255)")
                        .HasColumnName("token");

                    b.Property<Guid>("UserId")
                        .HasColumnType("char(36)")
                        .HasColumnName("user_id");

                    b.HasKey("Id")
                        .HasName("p_k_password_reset_tokens");

                    b.HasIndex("Token")
                        .IsUnique()
                        .HasDatabaseName("i_x_password_reset_tokens_token");

                    b.HasIndex("UserId")
                        .HasDatabaseName("i_x_password_reset_tokens_user_id");

                    b.ToTable("password_reset_tokens");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates.Psychologist", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("char(36)")
                        .HasColumnName("psychologist_id");

                    b.Property<string>("ProfessionalLicense")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("varchar(100)")
                        .HasColumnName("professional_license");

                    b.Property<string>("Specialty")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("varchar(100)")
                        .HasColumnName("specialty");

                    b.Property<string>("UniqueLinkingCode")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("varchar(50)")
                        .HasColumnName("unique_linking_code");

                    b.Property<Guid>("UserId")
                        .HasColumnType("char(36)")
                        .HasColumnName("user_id");

                    b.HasKey("Id")
                        .HasName("p_k_psychologists");

                    b.HasIndex("UniqueLinkingCode")
                        .IsUnique()
                        .HasDatabaseName("i_x_psychologists_unique_linking_code");

                    b.HasIndex("UserId")
                        .IsUnique()
                        .HasDatabaseName("i_x_psychologists_user_id");

                    b.ToTable("psychologists");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates.Student", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("char(36)")
                        .HasColumnName("student_id");

                    b.Property<string>("CurrentCycle")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("varchar(50)")
                        .HasColumnName("current_cycle");

                    b.Property<string>("LinkedPsychologistCode")
                        .HasMaxLength(50)
                        .HasColumnType("varchar(50)")
                        .HasColumnName("linked_psychologist_code");

                    b.Property<string>("SchoolOrUniversity")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("varchar(255)")
                        .HasColumnName("school_or_university");

                    b.Property<Guid>("UserId")
                        .HasColumnType("char(36)")
                        .HasColumnName("user_id");

                    b.HasKey("Id")
                        .HasName("p_k_students");

                    b.HasIndex("UserId")
                        .IsUnique()
                        .HasDatabaseName("i_x_students_user_id");

                    b.ToTable("students");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates.User", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("char(36)")
                        .HasColumnName("user_id");

                    b.Property<DateTimeOffset>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("varchar(255)")
                        .HasColumnName("email");

                    b.Property<bool>("IsSessionActive")
                        .HasColumnType("tinyint(1)")
                        .HasColumnName("is_session_active");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("varchar(255)")
                        .HasColumnName("password_hash");

                    b.Property<string>("Role")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("role");

                    b.HasKey("Id")
                        .HasName("p_k_users");

                    b.HasIndex("Email")
                        .IsUnique()
                        .HasDatabaseName("i_x_users_email");

                    b.ToTable("users");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Monitoring.Domain.Model.Aggregates.GroupComparisonReport", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<string>("AggregatedConclusions")
                        .IsRequired()
                        .HasMaxLength(4000)
                        .HasColumnType("varchar(4000)")
                        .HasColumnName("aggregated_conclusions");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<Guid>("PsychologistId")
                        .HasColumnType("char(36)")
                        .HasColumnName("psychologist_id");

                    b.Property<string>("SelectedGroupIds")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("varchar(500)")
                        .HasColumnName("selected_group_ids");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_group_comparison_reports");

                    b.HasIndex("PsychologistId")
                        .HasDatabaseName("i_x_group_comparison_reports_psychologist_id");

                    b.ToTable("group_comparison_reports");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Monitoring.Domain.Model.Aggregates.HistoricalProfile", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<Guid>("AssignedPsychologistId")
                        .HasColumnType("char(36)")
                        .HasColumnName("assigned_psychologist_id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<string>("Flags")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("varchar(64)")
                        .HasColumnName("flags");

                    b.Property<int?>("GroupId")
                        .HasColumnType("int")
                        .HasColumnName("group_id");

                    b.Property<DateTimeOffset>("LastActivityAt")
                        .HasColumnType("datetime")
                        .HasColumnName("last_activity_at");

                    b.Property<string>("ObservationSummary")
                        .IsRequired()
                        .HasMaxLength(240)
                        .HasColumnType("varchar(240)")
                        .HasColumnName("observation_summary");

                    b.Property<Guid>("StudentId")
                        .HasColumnType("char(36)")
                        .HasColumnName("student_id");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_historical_profiles");

                    b.HasIndex("AssignedPsychologistId")
                        .HasDatabaseName("i_x_historical_profiles_assigned_psychologist_id");

                    b.HasIndex("GroupId")
                        .HasDatabaseName("i_x_historical_profiles_group_id");

                    b.HasIndex("StudentId")
                        .IsUnique()
                        .HasDatabaseName("i_x_historical_profiles_student_id");

                    b.ToTable("historical_profiles");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Monitoring.Domain.Model.Aggregates.StudentGroup", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("varchar(200)")
                        .HasColumnName("description");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("varchar(50)")
                        .HasColumnName("name");

                    b.Property<Guid>("PsychologistId")
                        .HasColumnType("char(36)")
                        .HasColumnName("psychologist_id");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_student_groups");

                    b.HasIndex("PsychologistId", "Name")
                        .IsUnique()
                        .HasDatabaseName("i_x_student_groups_psychologist_id_name");

                    b.ToTable("student_groups");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Monitoring.Domain.Model.Aggregates.VocationalReport", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<string>("ContentSummary")
                        .IsRequired()
                        .HasMaxLength(4000)
                        .HasColumnType("varchar(4000)")
                        .HasColumnName("content_summary");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<bool>("IsValidatedByPsychologist")
                        .HasColumnType("tinyint(1)")
                        .HasColumnName("is_validated_by_psychologist");

                    b.Property<Guid>("PsychologistId")
                        .HasColumnType("char(36)")
                        .HasColumnName("psychologist_id");

                    b.Property<string>("ReportType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("varchar(30)")
                        .HasColumnName("report_type");

                    b.Property<Guid>("StudentId")
                        .HasColumnType("char(36)")
                        .HasColumnName("student_id");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.Property<DateTimeOffset?>("ValidatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("validated_at");

                    b.HasKey("Id")
                        .HasName("p_k_vocational_reports");

                    b.HasIndex("PsychologistId")
                        .HasDatabaseName("i_x_vocational_reports_psychologist_id");

                    b.HasIndex("StudentId")
                        .HasDatabaseName("i_x_vocational_reports_student_id");

                    b.ToTable("vocational_reports");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Monitoring.Domain.Model.Entities.ProfessionalObservation", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<string>("Agreements")
                        .IsRequired()
                        .HasMaxLength(1000)
                        .HasColumnType("varchar(1000)")
                        .HasColumnName("agreements");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<string>("DigitalSignature")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("varchar(64)")
                        .HasColumnName("digital_signature");

                    b.Property<int>("HistoricalProfileId")
                        .HasColumnType("int")
                        .HasColumnName("historical_profile_id");

                    b.Property<string>("ObservationText")
                        .IsRequired()
                        .HasMaxLength(2000)
                        .HasColumnType("varchar(2000)")
                        .HasColumnName("observation_text");

                    b.Property<Guid>("PsychologistId")
                        .HasColumnType("char(36)")
                        .HasColumnName("psychologist_id");

                    b.Property<DateTimeOffset?>("SessionDate")
                        .HasColumnType("datetime")
                        .HasColumnName("session_date");

                    b.Property<Guid>("StudentId")
                        .HasColumnType("char(36)")
                        .HasColumnName("student_id");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_professional_observations");

                    b.HasIndex("HistoricalProfileId")
                        .HasDatabaseName("i_x_professional_observations_historical_profile_id");

                    b.ToTable("professional_observations");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Tasks.Domain.Model.Aggregates.StudentTask", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<DateOnly?>("DueDate")
                        .HasColumnType("date")
                        .HasColumnName("due_date");

                    b.Property<int>("Order")
                        .HasColumnType("int")
                        .HasColumnName("display_order");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.Property<int>("StudentId")
                        .HasColumnType("int")
                        .HasColumnName("student_id");

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("varchar(200)")
                        .HasColumnName("title");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_student_tasks");

                    b.HasIndex("StudentId", "Order")
                        .HasDatabaseName("i_x_student_tasks_student_id_display_order");

                    b.ToTable("student_tasks");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.VocationalResources.Domain.Model.Aggregates.VocationalResource", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("char(36)")
                        .HasColumnName("resource_id");

                    b.Property<string>("Category")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("varchar(50)")
                        .HasColumnName("category");

                    b.Property<string>("CoverUrl")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("varchar(255)")
                        .HasColumnName("cover_url");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("description");

                    b.Property<string>("FileUrl")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("varchar(255)")
                        .HasColumnName("file_url");

                    b.Property<Guid>("PsychologistId")
                        .HasColumnType("char(36)")
                        .HasColumnName("psychologist_id");

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("varchar(150)")
                        .HasColumnName("title");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_vocational_resources");

                    b.HasIndex("PsychologistId")
                        .HasDatabaseName("i_x_vocational_resources_psychologist_id");

                    b.ToTable("vocational_resources");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates.GroupSession", b =>
                {
                    b.HasBaseType("VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates.Session");

                    b.Property<string>("GroupId")
                        .HasMaxLength(50)
                        .HasColumnType("varchar(50)")
                        .HasColumnName("group_id");

                    b.Property<string>("GroupingCriteria")
                        .HasMaxLength(255)
                        .HasColumnType("varchar(255)")
                        .HasColumnName("grouping_criteria");

                    b.Property<int>("MaxParticipants")
                        .HasColumnType("int")
                        .HasColumnName("max_participants");

                    b.ToTable("sessions");

                    b.HasDiscriminator().HasValue("GROUP");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates.IndividualSession", b =>
                {
                    b.HasBaseType("VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates.Session");

                    b.Property<Guid>("StudentId")
                        .HasColumnType("char(36)")
                        .HasColumnName("student_id");

                    b.HasIndex("StudentId")
                        .HasDatabaseName("i_x_sessions_student_id");

                    b.ToTable("sessions");

                    b.HasDiscriminator().HasValue("INDIVIDUAL");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates.TestResult", b =>
                {
                    b.HasOne("VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates.VocationalTest", null)
                        .WithMany()
                        .HasForeignKey("VocationalTestId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("f_k_test_results__vocational_test_vocational_test_id");

                    b.OwnsOne("VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects.AffinityProfile", "Scores", b1 =>
                        {
                            b1.Property<Guid>("Id")
                                .HasColumnType("char(36)")
                                .HasColumnName("id");

                            b1.Property<int>("Artistic")
                                .HasColumnType("int")
                                .HasColumnName("score_artistic");

                            b1.Property<int>("Conventional")
                                .HasColumnType("int")
                                .HasColumnName("score_conventional");

                            b1.Property<int>("Enterprising")
                                .HasColumnType("int")
                                .HasColumnName("score_enterprising");

                            b1.Property<int>("Investigative")
                                .HasColumnType("int")
                                .HasColumnName("score_investigative");

                            b1.Property<int>("Social")
                                .HasColumnType("int")
                                .HasColumnName("score_social");

                            b1.HasKey("Id")
                                .HasName("p_k_test_results");

                            b1.ToTable("test_results");

                            b1.WithOwner()
                                .HasForeignKey("Id")
                                .HasConstraintName("f_k_test_results_test_results_id");
                        });

                    b.OwnsMany("VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects.CareerMatch", "CareerMatches", b1 =>
                        {
                            b1.Property<int>("Id")
                                .ValueGeneratedOnAdd()
                                .HasColumnType("int")
                                .HasColumnName("id");

                            b1.Property<Guid>("CareerId")
                                .HasColumnType("char(36)")
                                .HasColumnName("career_id");

                            b1.Property<int>("Compatibility")
                                .HasColumnType("int")
                                .HasColumnName("compatibility");

                            b1.Property<Guid>("TestResultId")
                                .HasColumnType("char(36)")
                                .HasColumnName("test_result_id");

                            b1.HasKey("Id")
                                .HasName("p_k_career_matches");

                            b1.HasIndex("TestResultId")
                                .HasDatabaseName("i_x_career_matches_test_result_id");

                            b1.ToTable("career_matches");

                            b1.WithOwner()
                                .HasForeignKey("TestResultId")
                                .HasConstraintName("f_k_career_matches_test_results_test_result_id");
                        });

                    b.OwnsMany("VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects.TestAnswer", "Answers", b1 =>
                        {
                            b1.Property<int>("Id")
                                .ValueGeneratedOnAdd()
                                .HasColumnType("int")
                                .HasColumnName("id");

                            b1.Property<Guid>("QuestionId")
                                .HasColumnType("char(36)")
                                .HasColumnName("question_id");

                            b1.Property<Guid>("TestResultId")
                                .HasColumnType("char(36)")
                                .HasColumnName("test_result_id");

                            b1.Property<string>("Value")
                                .IsRequired()
                                .HasMaxLength(2000)
                                .HasColumnType("varchar(2000)")
                                .HasColumnName("value");

                            b1.HasKey("Id")
                                .HasName("p_k_test_answers");

                            b1.HasIndex("TestResultId")
                                .HasDatabaseName("i_x_test_answers_test_result_id");

                            b1.ToTable("test_answers");

                            b1.WithOwner()
                                .HasForeignKey("TestResultId")
                                .HasConstraintName("f_k_test_answers_test_results_test_result_id");
                        });

                    b.Navigation("Answers");

                    b.Navigation("CareerMatches");

                    b.Navigation("Scores")
                        .IsRequired();
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Assessments.Domain.Model.Entities.TestQuestion", b =>
                {
                    b.HasOne("VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates.VocationalTest", null)
                        .WithMany("Questions")
                        .HasForeignKey("VocationalTestId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("f_k_test_questions_vocational_tests_vocational_test_id");

                    b.OwnsMany("VocaFy.NextPath.Platform.Assessments.Domain.Model.ValueObjects.QuestionOption", "Options", b1 =>
                        {
                            b1.Property<int>("Id")
                                .ValueGeneratedOnAdd()
                                .HasColumnType("int")
                                .HasColumnName("id");

                            b1.Property<string>("Area")
                                .IsRequired()
                                .HasMaxLength(20)
                                .HasColumnType("varchar(20)")
                                .HasColumnName("area");

                            b1.Property<string>("Code")
                                .IsRequired()
                                .HasMaxLength(10)
                                .HasColumnType("varchar(10)")
                                .HasColumnName("code");

                            b1.Property<Guid>("TestQuestionId")
                                .HasColumnType("char(36)")
                                .HasColumnName("test_question_id");

                            b1.Property<string>("Text")
                                .IsRequired()
                                .HasMaxLength(240)
                                .HasColumnType("varchar(240)")
                                .HasColumnName("text");

                            b1.HasKey("Id")
                                .HasName("p_k_question_options");

                            b1.HasIndex("TestQuestionId")
                                .HasDatabaseName("i_x_question_options_test_question_id");

                            b1.ToTable("question_options");

                            b1.WithOwner()
                                .HasForeignKey("TestQuestionId")
                                .HasConstraintName("f_k_question_options_test_questions_test_question_id");
                        });

                    b.Navigation("Options");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.CareerExploration.Domain.Model.Aggregates.FavoriteCareer", b =>
                {
                    b.HasOne("VocaFy.NextPath.Platform.CareerExploration.Domain.Model.Aggregates.Career", null)
                        .WithMany()
                        .HasForeignKey("CareerId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("f_k_favorite_careers_careers_career_id");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Community.Domain.Model.Aggregates.Comment", b =>
                {
                    b.HasOne("VocaFy.NextPath.Platform.Community.Domain.Model.Aggregates.ForumThread", null)
                        .WithMany()
                        .HasForeignKey("ForumThreadId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("f_k_comments__forum_thread_forum_thread_id");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Community.Domain.Model.Aggregates.ForumThread", b =>
                {
                    b.HasOne("VocaFy.NextPath.Platform.Community.Domain.Model.Aggregates.InterestCommunity", null)
                        .WithMany()
                        .HasForeignKey("CommunityId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("f_k_forum_threads__interest_community_community_id");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Community.Domain.Model.Aggregates.InterestCommunity", b =>
                {
                    b.OwnsMany("VocaFy.NextPath.Platform.Community.Domain.Model.ValueObjects.CommunityMember", "Members", b1 =>
                        {
                            b1.Property<int>("Id")
                                .ValueGeneratedOnAdd()
                                .HasColumnType("int")
                                .HasColumnName("id");

                            b1.Property<Guid>("CommunityId")
                                .HasColumnType("char(36)")
                                .HasColumnName("community_id");

                            b1.Property<DateTime>("JoinedAt")
                                .HasColumnType("datetime(6)")
                                .HasColumnName("joined_at");

                            b1.Property<Guid>("StudentId")
                                .HasColumnType("char(36)")
                                .HasColumnName("student_id");

                            b1.HasKey("Id")
                                .HasName("p_k_community_members");

                            b1.HasIndex("CommunityId")
                                .HasDatabaseName("i_x_community_members_community_id");

                            b1.ToTable("community_members");

                            b1.WithOwner()
                                .HasForeignKey("CommunityId")
                                .HasConstraintName("f_k_community_members_interest_communities_community_id");
                        });

                    b.Navigation("Members");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates.PasswordResetToken", b =>
                {
                    b.HasOne("VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates.User", null)
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("f_k_password_reset_tokens__user_user_id");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates.Psychologist", b =>
                {
                    b.HasOne("VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates.User", null)
                        .WithOne()
                        .HasForeignKey("VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates.Psychologist", "UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("f_k_psychologists__user_user_id");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates.Student", b =>
                {
                    b.HasOne("VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates.User", null)
                        .WithOne()
                        .HasForeignKey("VocaFy.NextPath.Platform.Iam.Domain.Model.Aggregates.Student", "UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("f_k_students__user_user_id");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Monitoring.Domain.Model.Aggregates.HistoricalProfile", b =>
                {
                    b.HasOne("VocaFy.NextPath.Platform.Monitoring.Domain.Model.Aggregates.StudentGroup", null)
                        .WithMany()
                        .HasForeignKey("GroupId")
                        .OnDelete(DeleteBehavior.SetNull)
                        .HasConstraintName("f_k_historical_profiles__student_group_group_id");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Monitoring.Domain.Model.Entities.ProfessionalObservation", b =>
                {
                    b.HasOne("VocaFy.NextPath.Platform.Monitoring.Domain.Model.Aggregates.HistoricalProfile", null)
                        .WithMany("Observations")
                        .HasForeignKey("HistoricalProfileId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_prof_observations_profile");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Counseling.Domain.Model.Aggregates.GroupSession", b =>
                {
                    b.OwnsMany("VocaFy.NextPath.Platform.Counseling.Domain.Model.Entities.SessionParticipant", "Participants", b1 =>
                        {
                            b1.Property<Guid>("SessionId")
                                .HasColumnType("char(36)")
                                .HasColumnName("session_id");

                            b1.Property<Guid>("StudentId")
                                .HasColumnType("char(36)")
                                .HasColumnName("student_id");

                            b1.HasKey("SessionId", "StudentId")
                                .HasName("p_k_session_participants");

                            b1.HasIndex("StudentId")
                                .HasDatabaseName("i_x_session_participants_student_id");

                            b1.ToTable("session_participants", (string)null);

                            b1.WithOwner()
                                .HasForeignKey("SessionId")
                                .HasConstraintName("f_k_session_participants_sessions_session_id");
                        });

                    b.Navigation("Participants");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Assessments.Domain.Model.Aggregates.VocationalTest", b =>
                {
                    b.Navigation("Questions");
                });

            modelBuilder.Entity("VocaFy.NextPath.Platform.Monitoring.Domain.Model.Aggregates.HistoricalProfile", b =>
                {
                    b.Navigation("Observations");
                });
        }
    }
}
