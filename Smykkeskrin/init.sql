CREATE TABLE Users (
                       Id INT IDENTITY(1,1) PRIMARY KEY, -- IDENTITY(1,1) betyder autoincrement (id 1, 2, 3...)
                       FirstName NVARCHAR(100) NOT NULL,
                       LastName NVARCHAR(100) NOT NULL,
                       Username NVARCHAR(50) NOT NULL UNIQUE,
                       Password NVARCHAR(255) NOT NULL,
                       Email NVARCHAR(150) NOT NULL,
                       PhoneNumber NVARCHAR(20),
                       UserRole INT NOT NULL -- Vi gemmer jeres Enum (Vip, Admin, Bruger) som et tal
);
CREATE TABLE Jewlery (
                         Jewleryid INT IDENTITY(1,1) PRIMARY KEY,
                         Name NVARCHAR(100) NOT NULL,
                         Material NVARCHAR(50) NOT NULL,
                         Brand NVARCHAR(100) NOT NULL,
                         Price FLOAT NOT NULL,          
                         IsActive BIT NOT NULL DEFAULT 1, -- Matcher C# bool (1 = true, 0 = false)
                         ImgPth NVARCHAR(255), 
                         Type INT NOT NULL                
);
GO
CREATE TABLE UserJewlery (
                             UserId INT NOT NULL FOREIGN KEY REFERENCES Users(Id) ON DELETE CASCADE,
                             Jewleryid INT NOT NULL FOREIGN KEY REFERENCES Jewlery(Jewleryid) ON DELETE CASCADE,
                             PRIMARY KEY (UserId, Jewleryid)
);
CREATE TABLE feed (
    postId INT IDENTITY(1,1) PRIMARY KEY,
    Description VARCHAR(MAX) NULL, --Frihed til tekster længere end 255 tegn
    CreatedOn DATETIME2 NOT NULL,  --Mere præcis date-info end datetime
    UserId INT NOT NULL,
    ImagePath NVARCHAR(MAX) NULL,
    CONSTRAINT FK_feed_Users FOREIGN KEY (UserId) REFERENCES Users(Id)
);

SET IDENTITY_INSERT Users ON;
INSERT INTO Users (Id, FirstName, LastName, Username, Password, Email, PhoneNumber, UserRole)
VALUES
    (1,'Anders', 'Møller', 'admin_anders', 'Admin1234!', 'anders@smykkeskrin.dk', '11223344', 1),
    (2,'Freja', 'Lindqvist', 'freja_design', 'Vip1234!', 'freja@guldsmed.dk', '22334455', 0),
    (3,'Kasper', 'Vestergaard', 'kasper_guld', 'Vip1234!', 'kasper@smykkekunst.dk', '33445566', 0),
    (4,'Sofie', 'Hansen', 'sofie_h', 'Bruger1234!', 'sofie@mail.dk', '44556677', 2),
    (5,'Emma', 'Nielsen', 'emma_n', 'Bruger1234!', 'emma@mail.dk', NULL, 2),
    (6,'Oliver', 'Møller', 'oliver_style', 'HypeKing99#', 'oliver@mollerstyle.dk', '30987654', 0),
    (7,'Iben', 'Vang', 'vang_guld', 'GoldSmith2026$', 'iben@vangguld.dk', '40112233', 0),
    (8,'Cecilie', 'Holm', 'holm_jewels', 'CecilieHolm*88', 'cecilie@holmjewels.dk', '50667788', 0),
    (9,'Clara', 'Jensen', 'clara_sparkle', 'SparkleClara!1', 'clara@clarajensen.dk', '60554433', 0),
    (10,'Hannah', 'Bruun', 'bruun_haandvaerk', 'HannahBruun#2', 'hannah@bruunhaandvaerk.dk', '70889900', 0);

GO

SET IDENTITY_INSERT Users OFF;


INSERT INTO Jewlery ( Name, Material, Brand, Price, IsActive, ImgPth, Type)
VALUES
    ('Glat Guld Ring', 'Guld', 'Nordic Atelier', 1299.00, 1, '/images/ring1.png', 1),
    ('Snoet Guld Ring', 'Guld', 'Nordic Atelier', 999.00, 1, '/images/ring5.png', 1),
    ('Klassisk Sølv Ring', 'Sølv', 'Kyst & Form', 749.00, 1, '/images/ring6.png', 1),
    ('Hamret Bred Sølv Ring', 'Sølv', 'Kyst & Form', 1149.00, 1, '/images/ring7.png', 1),
    ('Minimalistisk Ring med Sten', 'Guld', 'Lumen Jewelry', 1499.00, 1, '/images/ring2.png', 1),
    ('Børstet Guld Ring', 'Guld', 'Kyst & Form', 849.00, 1, '/images/ring3.png', 1),
    ('Tynd Guld Ring', 'Guld', 'Nordic Atelier', 699.00, 1, '/images/ring4.png', 1),
    ('Signetring i Bronze', 'Bronze', 'Lumen Jewelry', 1399.00, 1, '/images/ring8.png', 1);

GO

INSERT INTO UserJewlery (UserId, JewleryId)
VALUES
    (1002, 1),
    (1002, 2),
    (1002, 3);


GO

INSERT INTO dbo.Jewlery (Name, Material, Brand, Price, IsActive, ImgPth, Type)
VALUES
    -- Ringe
    ('Aurelia', 'Sølv', 'Nordic Atelier', 2499.00, 1, '/images/AureliaringS.png', 1),
    ('Vesterhav', 'Sølv', 'Kyst & Form', 799.00, 1, '/images/VesterhavringS.png', 1),
    ('Solstice', 'Forgyldt Sølv', 'Lumen Jewelry', 1199.00, 1, '/images/SolsticeringF.png', 1),

    -- Halskæder
    ('Freja', 'Sølv & Perler', 'Kyst & Form', 649.00, 1, '/images/FrejaS.png', 3),
    ('Eline', 'Guld', 'Nordic Atelier', 1899.00, 1, '/images/ElineG.png', 3),
    ('Aether', 'Guld', 'Lumen Jewelry', 3299.00, 1, '/images/AetherG.png', 3),

    -- Øreringe
    ('Nova', 'Sølv', 'Lumen Jewelry', 599.00, 1, '/images/NovaS.png', 0),
    ('Celeste', 'Guld', 'Nordic Atelier', 4499.00, 1, '/images/CelesteG.png', 0),
    ('Siv', 'Sølv', 'Kyst & Form', 899.00, 1, '/images/SivS.png', 0),

    -- Armbånd
    ('Lyra', 'Sølv', 'Lumen Jewelry', 1499.00, 1, '/images/LyraS.png', 2),
    ('Astrid', 'Guld', 'Nordic Atelier', 2799.00, 1, '/images/AstridG.png', 2),
    ('Klit', 'Stål', 'Kyst & Form', 499.00, 1, '/images/KlitS.png', 2),

    -- Vedhæng & Brocher
    ('Selene', 'Guld', 'Lumen Jewelry', 449.00, 1, '/images/SeleneG.png', 4),
    ('Flora', 'Sølv', 'Nordic Atelier', 949.00, 0, '/images/FloraS.png', 4);

    -- Opdatér billeder i VIP feed
    UPDATE Feed
    SET ImagePath = '/images/feedpost1UserId2.png'
    WHERE postId = 1;

    UPDATE Feed
    SET ImagePath = '/images/feedpost2UserId3.png'
    WHERE postId = 2;

    UPDATE Feed
    SET ImagePath = '/images/feedpost3UserId6.png'
    WHERE postId = 3;

    
    UPDATE Feed
    SET ImagePath = '/images/feedpost4UserId7.png'
    WHERE postId = 4;

    
    UPDATE Feed
    SET ImagePath = '/images/feedpost5UserId8.png'
    WHERE postId = 5;

    
    UPDATE Feed
    SET ImagePath = '/images/feedpost6UserId9.png'
    WHERE postId = 6;

    
    UPDATE Feed
    SET ImagePath = '/images/feedpost7UserId10.png'
    WHERE postId = 7;