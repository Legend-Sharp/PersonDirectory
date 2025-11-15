IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Cities] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_Cities] PRIMARY KEY ([Id])
);

CREATE TABLE [Persons] (
    [Id] int NOT NULL IDENTITY,
    [FirstName] nvarchar(50) NOT NULL,
    [LastName] nvarchar(50) NOT NULL,
    [Gender] int NOT NULL,
    [PersonalNumber] varchar(11) NOT NULL,
    [BirthDate] date NOT NULL,
    [CityId] int NOT NULL,
    [PicturePath] nvarchar(200) NULL,
    CONSTRAINT [PK_Persons] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Persons_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [Cities] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [PersonPhones] (
    [Id] int NOT NULL IDENTITY,
    [PersonId] int NOT NULL,
    [Type] int NOT NULL,
    [Number] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_PersonPhones] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PersonPhones_Persons_PersonId] FOREIGN KEY ([PersonId]) REFERENCES [Persons] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [PersonRelations] (
    [Id] int NOT NULL IDENTITY,
    [PersonId] int NOT NULL,
    [RelatedPersonId] int NOT NULL,
    [RelationType] int NOT NULL,
    CONSTRAINT [PK_PersonRelations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PersonRelations_Persons_PersonId] FOREIGN KEY ([PersonId]) REFERENCES [Persons] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_PersonRelations_Persons_RelatedPersonId] FOREIGN KEY ([RelatedPersonId]) REFERENCES [Persons] ([Id])
);

CREATE INDEX [IX_PersonPhones_PersonId] ON [PersonPhones] ([PersonId]);

CREATE UNIQUE INDEX [IX_PersonRelations_PersonId_RelatedPersonId_RelationType] ON [PersonRelations] ([PersonId], [RelatedPersonId], [RelationType]);

CREATE INDEX [IX_PersonRelations_RelatedPersonId] ON [PersonRelations] ([RelatedPersonId]);

CREATE INDEX [IX_Persons_CityId] ON [Persons] ([CityId]);

CREATE UNIQUE INDEX [IX_Persons_PersonalNumber] ON [Persons] ([PersonalNumber]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251114102640_InitialCreate', N'9.0.10');

COMMIT;
GO

