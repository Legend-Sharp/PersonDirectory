IF DB_ID('PersonDirectory') IS NULL
    CREATE DATABASE PersonDirectory;
GO

USE PersonDirectory;
GO

CREATE TABLE Cities
(
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Cities PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Persons
(
    Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Persons PRIMARY KEY,
    FirstName       NVARCHAR(50)  NOT NULL,
    LastName        NVARCHAR(50)  NOT NULL,
    Gender          INT           NOT NULL, -- 0 = Female, 1 = Male
    PersonalNumber  VARCHAR(11)   NOT NULL,
    BirthDate       DATE          NOT NULL,
    CityId          INT           NOT NULL,
    PicturePath     NVARCHAR(200) NULL,

    CONSTRAINT UQ_Persons_PersonalNumber UNIQUE (PersonalNumber),
    CONSTRAINT FK_Persons_Cities_CityId FOREIGN KEY (CityId)
        REFERENCES Cities(Id) ON DELETE NO ACTION
);
GO

CREATE TABLE PersonPhones
(
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PersonPhones PRIMARY KEY,
    PersonId  INT           NOT NULL,
    [Type]    INT           NOT NULL,
    [Number]  NVARCHAR(50)  NOT NULL,

    CONSTRAINT FK_PersonPhones_Persons_PersonId FOREIGN KEY (PersonId)
        REFERENCES Persons(Id) ON DELETE CASCADE
    );
GO

CREATE TABLE PersonRelations
(
    Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PersonRelations PRIMARY KEY,
    PersonId        INT NOT NULL,
    RelatedPersonId INT NOT NULL,
    RelationType    INT NOT NULL,

    CONSTRAINT FK_PersonRelations_Persons_PersonId FOREIGN KEY (PersonId)
        REFERENCES Persons(Id) ON DELETE CASCADE,

    CONSTRAINT FK_PersonRelations_Persons_RelatedPersonId FOREIGN KEY (RelatedPersonId)
        REFERENCES Persons(Id) ON DELETE NO ACTION
);
GO

CREATE UNIQUE INDEX IX_PersonRelations_Person_Related_Type
    ON PersonRelations(PersonId, RelatedPersonId, RelationType);
GO

INSERT INTO Cities (Name) VALUES
(N'Tbilisi'),
(N'Batumi'),
(N'Kutaisi');
GO

INSERT INTO Persons (FirstName, LastName, Gender, PersonalNumber, BirthDate, CityId, PicturePath)
VALUES
(N'გიორგი', N'ბერიძე', 1, '01001001001', '1990-01-10', 1, NULL),
(N'ანა',    N'ქავთარაძე', 0, '01001001002', '1995-05-15', 1, NULL),
(N'ლაშა',   N'გელაშვილი', 1, '01001001003', '1988-03-20', 2, NULL);
GO

INSERT INTO PersonPhones (PersonId, [Type], [Number]) VALUES
(1, 0, N'599111111'),
(1, 1, N'322123456'),
(2, 0, N'595222222'),
(3, 0, N'577333333'),
(3, 2, N'042123456');
GO

INSERT INTO PersonRelations (PersonId, RelatedPersonId, RelationType) VALUES
(1, 2, 2),
(1, 3, 0),
(2, 1, 2);
GO
