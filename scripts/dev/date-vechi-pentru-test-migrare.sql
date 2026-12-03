-- DOAR PENTRU TEST LOCAL. Nu rula pe producție.
-- Pune într-o bază aflată la migrarea AddSlug date în formatul vechi, ca să verifici migrarea DezvoltareV1:
--   dotnet dotnet-ef database update AddSlug --project Infrastructure --startup-project Api
--   sqlcmd -S "(localdb)\MSSQLLocalDB" -d AutenticulDev -i scripts\dev\date-vechi-pentru-test-migrare.sql
--   dotnet dotnet-ef database update --project Infrastructure --startup-project Api
-- Contul de test: admin / admin (doar local).

SET NOCOUNT ON;

DECLARE @now datetime2 = SYSUTCDATETIME();

INSERT INTO Users (Id, UserName, Email, Password, Score, LoginCounter, CreatedDate)
VALUES
 ('17d8ff1b-ac63-48cc-42f8-08dd12f5870b', N'admin', N'admin@example.test',
  N'$2a$11$cSvLi0y/8JclHAPCNRKrd.248iZnX2Pfe8MaO0QLcgz/a4iTihbtu', 0, 0, @now),
 ('22222222-2222-2222-2222-222222222222', N'jucator', N'jucator@example.test',
  N'$2a$11$cSvLi0y/8JclHAPCNRKrd.248iZnX2Pfe8MaO0QLcgz/a4iTihbtu', 15, 4, @now);

DECLARE @inainte uniqueidentifier = NEWID(), @t1 uniqueidentifier = NEWID(), @nou uniqueidentifier = NEWID(), @tutorial uniqueidentifier = NEWID();
INSERT INTO Categories (Id, Name, CreatedDate) VALUES
 (@inainte, N'inainte-de-sarcina', @now),
 (@t1, N'trimestrul1', @now),
 (@nou, N'nou-nascut', @now),
 (@tutorial, N'tehnologie-tutorial', @now);

INSERT INTO Articles (Id, Title, Description, Content, Author, ImagePath, CategoryId, CreatedDate, Slug, Summary, Tags) VALUES
 (NEWID(), N'Analizele de făcut înainte de sarcină', N'',
  N'Înainte de sarcină merită să discuți cu medicul de familie despre analize.' + CHAR(10) + N'Fiecare caz e diferit.' + CHAR(10) + CHAR(10) + N'Un al doilea paragraf, scris ca text simplu.',
  N'admin', N'', @inainte, DATEADD(day, -30, @now), N'analize-inainte-de-sarcina', N'Ce analize discuți cu medicul înainte de sarcină.', N'[]'),
 (NEWID(), N'Primele săptămâni de sarcină', N'Ce se schimbă în primul trimestru.',
  N'Text vechi despre trimestrul 1.', N'admin', N'', @t1, DATEADD(day, -20, @now), N'', N'', N'["sarcina"]'),
 (NEWID(), N'Somnul nou-născutului', N'Cum arată somnul în primele săptămâni.',
  N'Text vechi despre somnul nou-născutului.', N'admin', N'', @nou, DATEADD(day, -10, @now), N'somnul-nou-nascutului', N'', N'nu e json'),
 (NEWID(), N'Somnul nou-născutului (copie)', N'Același subiect, a doua oară.',
  N'Duplicat cu aceeași adresă.', N'admin', N'', @nou, DATEADD(day, -5, @now), N'somnul-nou-nascutului', N'', N'[]'),
 (NEWID(), N'Cum îți faci un cont de email', N'Tutorial vechi.',
  N'Pașii pentru un cont de email.', N'admin', N'', @tutorial, DATEADD(day, -40, @now), N'cont-email', N'', N'[]');

PRINT 'Date vechi inserate.';
