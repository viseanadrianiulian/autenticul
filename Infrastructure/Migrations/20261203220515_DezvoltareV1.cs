using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Autenticul.Gaming.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DezvoltareV1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Articles_Categories_CategoryId",
                table: "Articles");

            migrationBuilder.DropTable(
                name: "Bets");

            migrationBuilder.DropTable(
                name: "Prizes");

            migrationBuilder.DropTable(
                name: "Streamers");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropColumn(
                name: "LoginCounter",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Score",
                table: "Users");

            // Rezumatul vechi (Summary) intră în Description, dacă Description e gol.
            migrationBuilder.Sql(@"
UPDATE Articles SET Description = Summary
WHERE (Description IS NULL OR LTRIM(RTRIM(Description)) = '') AND Summary IS NOT NULL AND Summary <> '';");

            migrationBuilder.DropColumn(
                name: "Summary",
                table: "Articles");

            // Coloanele devin mai scurte: tăiem din timp valorile prea lungi ca ALTER să nu eșueze.
            migrationBuilder.Sql(@"
UPDATE Users SET UserName = LEFT(UserName, 100) WHERE LEN(UserName) > 100;
UPDATE Users SET Email = LEFT(ISNULL(Email, ''), 200) WHERE Email IS NULL OR LEN(Email) > 200;
UPDATE Categories SET Name = LEFT(Name, 100) WHERE LEN(Name) > 100;
UPDATE Articles SET Title = LEFT(Title, 200) WHERE LEN(Title) > 200;
UPDATE Articles SET Slug = LEFT(Slug, 120) WHERE LEN(Slug) > 120;
UPDATE Articles SET ImagePath = ISNULL(LEFT(ImagePath, 500), '') WHERE ImagePath IS NULL OR LEN(ImagePath) > 500;
UPDATE Articles SET Author = ISNULL(LEFT(Author, 120), '') WHERE Author IS NULL OR LEN(Author) > 120;
UPDATE Articles SET Description = ISNULL(Description, '') WHERE Description IS NULL;
UPDATE Articles SET Content = ISNULL(Content, '') WHERE Content IS NULL;");

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "Users",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<bool>(
                name: "IsAdmin",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Categories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "Categories",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Categories",
                type: "nvarchar(400)",
                maxLength: 400,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Icon",
                table: "Categories",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Categories",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ParentId",
                table: "Categories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Categories",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "Categories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Articles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Slug",
                table: "Articles",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ImagePath",
                table: "Articles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Author",
                table: "Articles",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<bool>(
                name: "IsPublished",
                table: "Articles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PublishedDate",
                table: "Articles",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReadingMinutes",
                table: "Articles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ReviewedBy",
                table: "Articles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Sources",
                table: "Articles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ViewCount",
                table: "Articles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Color", "CreatedBy", "CreatedDate", "Description", "Icon", "IsActive", "LastModifiedBy", "LastModifiedDate", "Name", "ParentId", "Slug", "SortOrder" },
                values: new object[] { new Guid("8b1d2c3e-0001-4a5b-9c6d-000000000001"), "", "seed", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Pentru tine, familia ta și banii voștri. Ghiduri scrise din experiență, verificate, cu surse.", "", true, null, null, "Dezvoltare", null, "dezvoltare", 1 });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Color", "CreatedBy", "CreatedDate", "Description", "Icon", "IsActive", "LastModifiedBy", "LastModifiedDate", "Name", "ParentId", "Slug", "SortOrder" },
                values: new object[] { new Guid("8b1d2c3e-0002-4a5b-9c6d-000000000002"), "", "seed", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Firme verificate după criterii publice.", "", false, null, null, "Recomandări Firme", null, "firme", 2 });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Color", "CreatedBy", "CreatedDate", "Description", "Icon", "IsActive", "LastModifiedBy", "LastModifiedDate", "Name", "ParentId", "Slug", "SortOrder" },
                values: new object[,]
                {
                    { new Guid("8b1d2c3e-0101-4a5b-9c6d-000000000101"), "rose", "seed", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sarcina, nașterea și primii 2 ani, din perspectiva mamei.", "heart", true, null, null, "Mama și Bebe", new Guid("8b1d2c3e-0001-4a5b-9c6d-000000000001"), "mama-si-bebe", 1 },
                    { new Guid("8b1d2c3e-0102-4a5b-9c6d-000000000102"), "blue", "seed", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Amândoi părinții, cuplul și legătura cu copilul.", "people", true, null, null, "Părinți buni", new Guid("8b1d2c3e-0001-4a5b-9c6d-000000000001"), "parinti-buni", 2 },
                    { new Guid("8b1d2c3e-0103-4a5b-9c6d-000000000103"), "amber", "seed", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Banii explicați pe înțelesul copiilor, pe vârste.", "coin", true, null, null, "Educație financiară copii", new Guid("8b1d2c3e-0001-4a5b-9c6d-000000000001"), "educatie-financiara-copii", 3 },
                    { new Guid("8b1d2c3e-0104-4a5b-9c6d-000000000104"), "green", "seed", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Buget, economii, datorii și primii pași spre investiții.", "chart", true, null, null, "Educație financiară adulți", new Guid("8b1d2c3e-0001-4a5b-9c6d-000000000001"), "educatie-financiara-adulti", 4 },
                    { new Guid("8b1d2c3e-0105-4a5b-9c6d-000000000105"), "violet", "seed", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Obiceiuri, emoții, odihnă și relații sănătoase.", "balance", true, null, null, "Un om echilibrat", new Guid("8b1d2c3e-0001-4a5b-9c6d-000000000001"), "un-om-echilibrat", 5 }
                });

            MigrateExistingData(migrationBuilder);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_ParentId",
                table: "Categories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Slug",
                table: "Categories",
                column: "Slug",
                unique: true,
                filter: "[Slug] <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_IsPublished_CategoryId_PublishedDate",
                table: "Articles",
                columns: new[] { "IsPublished", "CategoryId", "PublishedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Articles_IsPublished_ViewCount",
                table: "Articles",
                columns: new[] { "IsPublished", "ViewCount" });

            migrationBuilder.CreateIndex(
                name: "IX_Articles_Slug",
                table: "Articles",
                column: "Slug",
                unique: true,
                filter: "[Slug] <> ''");

            migrationBuilder.AddForeignKey(
                name: "FK_Articles_Categories_CategoryId",
                table: "Articles",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Categories_ParentId",
                table: "Categories",
                column: "ParentId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <summary>
        /// Aduce articolele și utilizatorii existenți în structura nouă:
        /// - articolele din vechile etape (trimestrul1, nou-nascut etc.) trec în „Mama și Bebe”,
        ///   iar etapa rămâne ca etichetă; ele sunt publicate, cu data publicării = data creării;
        /// - articolele din categorii fără corespondent (ex: tutoriale) devin ciorne în „Un om echilibrat”,
        ///   cu o etichetă „De recategorisit: ...”, ca adminul să decidă unde merg;
        /// - adresele (slug) goale sau duplicate se repară; timpul de citire se estimează;
        /// - categoriile vechi se șterg;
        /// - vechiul admin (Id fix din cod) și utilizatorul „admin” primesc IsAdmin = 1.
        /// </summary>
        private static void MigrateExistingData(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DECLARE @mama uniqueidentifier = '8b1d2c3e-0101-4a5b-9c6d-000000000101';
DECLARE @echilibrat uniqueidentifier = '8b1d2c3e-0105-4a5b-9c6d-000000000105';

DECLARE @Stages TABLE (OldName nvarchar(100) PRIMARY KEY, Label nvarchar(100) NULL);
INSERT INTO @Stages (OldName, Label) VALUES
  (N'mama-si-bebe', NULL),
  (N'inainte-de-sarcina', N'Înainte de sarcină'),
  (N'trimestrul1', N'Trimestrul 1'),
  (N'trimestrul2', N'Trimestrul 2'),
  (N'trimestrul3', N'Trimestrul 3'),
  (N'nou-nascut', N'Nou-născut'),
  (N'sugarul', N'Sugarul'),
  (N'toddler', N'Toddler');

-- Etichetele sunt un tablou JSON; repară valorile care nu sunt JSON valid.
UPDATE Articles SET Tags = N'[]' WHERE Tags IS NULL OR ISJSON(Tags) = 0;

DECLARE @Old TABLE (Id uniqueidentifier PRIMARY KEY, Name nvarchar(100));
INSERT INTO @Old (Id, Name)
-- Numele vechi erau scrise și cu spații („Inainte de sarcina”, „Nou nascut”): spațiile devin cratime.
SELECT Id, REPLACE(LOWER(LTRIM(RTRIM(Name))), N' ', N'-') FROM Categories WHERE ParentId IS NULL AND Slug = '';

-- 1. Articolele din etapele Mama și Bebe.
UPDATE a SET
  a.Tags = CASE WHEN s.Label IS NULL THEN a.Tags ELSE JSON_MODIFY(a.Tags, 'append $', s.Label) END,
  a.CategoryId = @mama,
  a.IsPublished = 1
FROM Articles a
JOIN @Old o ON o.Id = a.CategoryId
JOIN @Stages s ON s.OldName = o.Name;

-- 2. Restul articolelor din categorii vechi: ciorne de recategorisit.
UPDATE a SET
  a.Tags = JSON_MODIFY(a.Tags, 'append $', N'De recategorisit: ' + ISNULL(o.Name, N'necunoscut')),
  a.CategoryId = @echilibrat,
  a.IsPublished = 0
FROM Articles a
LEFT JOIN @Old o ON o.Id = a.CategoryId
WHERE a.CategoryId NOT IN (SELECT Id FROM Categories WHERE Slug <> '');

-- 3. Date de publicare, autor, timp de citire.
UPDATE Articles SET PublishedDate = CreatedDate WHERE IsPublished = 1 AND PublishedDate IS NULL;
UPDATE Articles SET Author = N'Echipa Autenticul' WHERE Author = '' OR LOWER(Author) = 'admin';
UPDATE Articles SET ReadingMinutes = CASE WHEN LEN(Content) / 1200 < 1 THEN 1 ELSE LEN(Content) / 1200 END;

-- 4. Adrese: goale -> din Id; apoi duplicatele primesc un sufix.
UPDATE Articles SET Slug = N'articol-' + LOWER(LEFT(CONVERT(nvarchar(36), Id), 8)) WHERE LTRIM(RTRIM(Slug)) = '';
WITH d AS (
  SELECT Slug, Id, ROW_NUMBER() OVER (PARTITION BY Slug ORDER BY CreatedDate, Id) AS rn FROM Articles
)
UPDATE d SET Slug = LEFT(Slug, 110) + N'-' + CAST(rn AS nvarchar(10)) WHERE rn > 1;

-- 5. Categoriile vechi nu mai au articole: le ștergem.
DELETE FROM Categories WHERE Slug = '' AND Id NOT IN (SELECT DISTINCT CategoryId FROM Articles);

-- 6. Administratorii.
UPDATE Users SET IsAdmin = 1 WHERE Id = '17d8ff1b-ac63-48cc-42f8-08dd12f5870b' OR UserName = N'admin';
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Atenție: Down refăce doar structura. Datele de gaming șterse și categoriile vechi nu se pot recupera:
            // pentru întoarcere folosește backup-ul bazei făcut înainte de migrare.
            migrationBuilder.DropForeignKey(
                name: "FK_Articles_Categories_CategoryId",
                table: "Articles");

            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Categories_ParentId",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Categories_ParentId",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Categories_Slug",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Articles_IsPublished_CategoryId_PublishedDate",
                table: "Articles");

            migrationBuilder.DropIndex(
                name: "IX_Articles_IsPublished_ViewCount",
                table: "Articles");

            migrationBuilder.DropIndex(
                name: "IX_Articles_Slug",
                table: "Articles");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8b1d2c3e-0002-4a5b-9c6d-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8b1d2c3e-0101-4a5b-9c6d-000000000101"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8b1d2c3e-0102-4a5b-9c6d-000000000102"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8b1d2c3e-0103-4a5b-9c6d-000000000103"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8b1d2c3e-0104-4a5b-9c6d-000000000104"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8b1d2c3e-0105-4a5b-9c6d-000000000105"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("8b1d2c3e-0001-4a5b-9c6d-000000000001"));

            migrationBuilder.DropColumn(
                name: "IsAdmin",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "Icon",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "IsPublished",
                table: "Articles");

            migrationBuilder.DropColumn(
                name: "PublishedDate",
                table: "Articles");

            migrationBuilder.DropColumn(
                name: "ReadingMinutes",
                table: "Articles");

            migrationBuilder.DropColumn(
                name: "ReviewedBy",
                table: "Articles");

            migrationBuilder.DropColumn(
                name: "Sources",
                table: "Articles");

            migrationBuilder.DropColumn(
                name: "ViewCount",
                table: "Articles");

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<int>(
                name: "LoginCounter",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Score",
                table: "Users",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Categories",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Articles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Slug",
                table: "Articles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120);

            migrationBuilder.AlterColumn<string>(
                name: "ImagePath",
                table: "Articles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldDefaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Articles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(400)",
                oldMaxLength: 400);

            migrationBuilder.AlterColumn<string>(
                name: "Author",
                table: "Articles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120,
                oldDefaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Summary",
                table: "Articles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BetsActive = table.Column<bool>(type: "bit", nullable: false),
                    Choice1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Choice2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Choice3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CorrectChoice = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Prizes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Month = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prizes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Streamers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FacebookName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FacebookUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InstagramName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InstagramUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Interests = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TiktokName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TiktokUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TwitchChannel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TwitchUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UsualHours = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YoutubeChannel1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YoutubeChannel1Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YoutubeChannel2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YoutubeChannel2Url = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Streamers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Choice = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsFinished = table.Column<bool>(type: "bit", nullable: false),
                    IsWon = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bets_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bets_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bets_EventId",
                table: "Bets",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Bets_UserId",
                table: "Bets",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Articles_Categories_CategoryId",
                table: "Articles",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
