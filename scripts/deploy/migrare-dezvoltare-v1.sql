BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Articles] DROP CONSTRAINT [FK_Articles_Categories_CategoryId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    DROP TABLE [Bets];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    DROP TABLE [Prizes];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    DROP TABLE [Streamers];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    DROP TABLE [Events];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'LoginCounter');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [Users] DROP COLUMN [LoginCounter];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'Score');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [Users] DROP COLUMN [Score];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN

    UPDATE Articles SET Description = Summary
    WHERE (Description IS NULL OR LTRIM(RTRIM(Description)) = '') AND Summary IS NOT NULL AND Summary <> '';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Articles]') AND [c].[name] = N'Summary');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Articles] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [Articles] DROP COLUMN [Summary];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN

    UPDATE Users SET UserName = LEFT(UserName, 100) WHERE LEN(UserName) > 100;
    UPDATE Users SET Email = LEFT(ISNULL(Email, ''), 200) WHERE Email IS NULL OR LEN(Email) > 200;
    UPDATE Categories SET Name = LEFT(Name, 100) WHERE LEN(Name) > 100;
    UPDATE Articles SET Title = LEFT(Title, 200) WHERE LEN(Title) > 200;
    UPDATE Articles SET Slug = LEFT(Slug, 120) WHERE LEN(Slug) > 120;
    UPDATE Articles SET ImagePath = ISNULL(LEFT(ImagePath, 500), '') WHERE ImagePath IS NULL OR LEN(ImagePath) > 500;
    UPDATE Articles SET Author = ISNULL(LEFT(Author, 120), '') WHERE Author IS NULL OR LEN(Author) > 120;
    UPDATE Articles SET Description = ISNULL(Description, '') WHERE Description IS NULL;
    UPDATE Articles SET Content = ISNULL(Content, '') WHERE Content IS NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'UserName');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [Users] ALTER COLUMN [UserName] nvarchar(100) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'Email');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT [' + @var4 + '];');
    ALTER TABLE [Users] ALTER COLUMN [Email] nvarchar(200) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Users] ADD [IsAdmin] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    DECLARE @var5 sysname;
    SELECT @var5 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Categories]') AND [c].[name] = N'Name');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [Categories] DROP CONSTRAINT [' + @var5 + '];');
    ALTER TABLE [Categories] ALTER COLUMN [Name] nvarchar(100) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Categories] ADD [Color] nvarchar(20) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Categories] ADD [Description] nvarchar(400) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Categories] ADD [Icon] nvarchar(20) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Categories] ADD [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Categories] ADD [ParentId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Categories] ADD [Slug] nvarchar(120) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Categories] ADD [SortOrder] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    DECLARE @var6 sysname;
    SELECT @var6 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Articles]') AND [c].[name] = N'Title');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [Articles] DROP CONSTRAINT [' + @var6 + '];');
    ALTER TABLE [Articles] ALTER COLUMN [Title] nvarchar(200) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    DECLARE @var7 sysname;
    SELECT @var7 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Articles]') AND [c].[name] = N'Slug');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [Articles] DROP CONSTRAINT [' + @var7 + '];');
    ALTER TABLE [Articles] ALTER COLUMN [Slug] nvarchar(120) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    DECLARE @var8 sysname;
    SELECT @var8 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Articles]') AND [c].[name] = N'ImagePath');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [Articles] DROP CONSTRAINT [' + @var8 + '];');
    ALTER TABLE [Articles] ALTER COLUMN [ImagePath] nvarchar(500) NOT NULL;
    ALTER TABLE [Articles] ADD DEFAULT N'' FOR [ImagePath];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    DECLARE @var9 sysname;
    SELECT @var9 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Articles]') AND [c].[name] = N'Author');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [Articles] DROP CONSTRAINT [' + @var9 + '];');
    ALTER TABLE [Articles] ALTER COLUMN [Author] nvarchar(120) NOT NULL;
    ALTER TABLE [Articles] ADD DEFAULT N'' FOR [Author];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Articles] ADD [IsPublished] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Articles] ADD [PublishedDate] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Articles] ADD [ReadingMinutes] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Articles] ADD [ReviewedBy] nvarchar(200) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Articles] ADD [Sources] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Articles] ADD [ViewCount] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Color', N'CreatedBy', N'CreatedDate', N'Description', N'Icon', N'IsActive', N'LastModifiedBy', N'LastModifiedDate', N'Name', N'ParentId', N'Slug', N'SortOrder') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] ON;
    EXEC(N'INSERT INTO [Categories] ([Id], [Color], [CreatedBy], [CreatedDate], [Description], [Icon], [IsActive], [LastModifiedBy], [LastModifiedDate], [Name], [ParentId], [Slug], [SortOrder])
    VALUES (''8b1d2c3e-0001-4a5b-9c6d-000000000001'', N'''', N''seed'', ''2026-12-01T00:00:00.0000000Z'', N''Pentru tine, familia ta și banii voștri. Ghiduri scrise din experiență, verificate, cu surse.'', N'''', CAST(1 AS bit), NULL, NULL, N''Dezvoltare'', NULL, N''dezvoltare'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Color', N'CreatedBy', N'CreatedDate', N'Description', N'Icon', N'IsActive', N'LastModifiedBy', N'LastModifiedDate', N'Name', N'ParentId', N'Slug', N'SortOrder') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Color', N'CreatedBy', N'CreatedDate', N'Description', N'Icon', N'IsActive', N'LastModifiedBy', N'LastModifiedDate', N'Name', N'ParentId', N'Slug', N'SortOrder') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] ON;
    EXEC(N'INSERT INTO [Categories] ([Id], [Color], [CreatedBy], [CreatedDate], [Description], [Icon], [IsActive], [LastModifiedBy], [LastModifiedDate], [Name], [ParentId], [Slug], [SortOrder])
    VALUES (''8b1d2c3e-0002-4a5b-9c6d-000000000002'', N'''', N''seed'', ''2026-12-01T00:00:00.0000000Z'', N''Firme verificate după criterii publice.'', N'''', CAST(0 AS bit), NULL, NULL, N''Recomandări Firme'', NULL, N''firme'', 2)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Color', N'CreatedBy', N'CreatedDate', N'Description', N'Icon', N'IsActive', N'LastModifiedBy', N'LastModifiedDate', N'Name', N'ParentId', N'Slug', N'SortOrder') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Color', N'CreatedBy', N'CreatedDate', N'Description', N'Icon', N'IsActive', N'LastModifiedBy', N'LastModifiedDate', N'Name', N'ParentId', N'Slug', N'SortOrder') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] ON;
    EXEC(N'INSERT INTO [Categories] ([Id], [Color], [CreatedBy], [CreatedDate], [Description], [Icon], [IsActive], [LastModifiedBy], [LastModifiedDate], [Name], [ParentId], [Slug], [SortOrder])
    VALUES (''8b1d2c3e-0101-4a5b-9c6d-000000000101'', N''rose'', N''seed'', ''2026-12-01T00:00:00.0000000Z'', N''Sarcina, nașterea și primii 2 ani, din perspectiva mamei.'', N''heart'', CAST(1 AS bit), NULL, NULL, N''Mama și Bebe'', ''8b1d2c3e-0001-4a5b-9c6d-000000000001'', N''mama-si-bebe'', 1),
    (''8b1d2c3e-0102-4a5b-9c6d-000000000102'', N''blue'', N''seed'', ''2026-12-01T00:00:00.0000000Z'', N''Amândoi părinții, cuplul și legătura cu copilul.'', N''people'', CAST(1 AS bit), NULL, NULL, N''Părinți buni'', ''8b1d2c3e-0001-4a5b-9c6d-000000000001'', N''parinti-buni'', 2),
    (''8b1d2c3e-0103-4a5b-9c6d-000000000103'', N''amber'', N''seed'', ''2026-12-01T00:00:00.0000000Z'', N''Banii explicați pe înțelesul copiilor, pe vârste.'', N''coin'', CAST(1 AS bit), NULL, NULL, N''Educație financiară copii'', ''8b1d2c3e-0001-4a5b-9c6d-000000000001'', N''educatie-financiara-copii'', 3),
    (''8b1d2c3e-0104-4a5b-9c6d-000000000104'', N''green'', N''seed'', ''2026-12-01T00:00:00.0000000Z'', N''Buget, economii, datorii și primii pași spre investiții.'', N''chart'', CAST(1 AS bit), NULL, NULL, N''Educație financiară adulți'', ''8b1d2c3e-0001-4a5b-9c6d-000000000001'', N''educatie-financiara-adulti'', 4),
    (''8b1d2c3e-0105-4a5b-9c6d-000000000105'', N''violet'', N''seed'', ''2026-12-01T00:00:00.0000000Z'', N''Obiceiuri, emoții, odihnă și relații sănătoase.'', N''balance'', CAST(1 AS bit), NULL, NULL, N''Un om echilibrat'', ''8b1d2c3e-0001-4a5b-9c6d-000000000001'', N''un-om-echilibrat'', 5)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Color', N'CreatedBy', N'CreatedDate', N'Description', N'Icon', N'IsActive', N'LastModifiedBy', N'LastModifiedDate', N'Name', N'ParentId', N'Slug', N'SortOrder') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN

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

END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    CREATE INDEX [IX_Categories_ParentId] ON [Categories] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Categories_Slug] ON [Categories] ([Slug]) WHERE [Slug] <> ''''');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    CREATE INDEX [IX_Articles_IsPublished_CategoryId_PublishedDate] ON [Articles] ([IsPublished], [CategoryId], [PublishedDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    CREATE INDEX [IX_Articles_IsPublished_ViewCount] ON [Articles] ([IsPublished], [ViewCount]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Articles_Slug] ON [Articles] ([Slug]) WHERE [Slug] <> ''''');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Articles] ADD CONSTRAINT [FK_Articles_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    ALTER TABLE [Categories] ADD CONSTRAINT [FK_Categories_Categories_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203220515_DezvoltareV1'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203220515_DezvoltareV1', N'8.0.10');
END;
GO

COMMIT;
GO

