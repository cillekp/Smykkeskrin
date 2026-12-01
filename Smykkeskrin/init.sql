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
GO

INSERT INTO Users (FirstName, LastName, Username, Password, Email, PhoneNumber, UserRole)
VALUES
    ('Anders', 'Møller', 'admin_anders', 'Admin1234!', 'anders@smykkeskrin.dk', '11223344', 1),
    ('Freja', 'Lindqvist', 'freja_design', 'Vip1234!', 'freja@guldsmed.dk', '22334455', 0),
    ('Kasper', 'Vestergaard', 'kasper_guld', 'Vip1234!', 'kasper@smykkekunst.dk', '33445566', 0),
    ('Sofie', 'Hansen', 'sofie_h', 'Bruger1234!', 'sofie@mail.dk', '44556677', 2),
    ('Emma', 'Nielsen', 'emma_n', 'Bruger1234!', 'emma@mail.dk', NULL, 2);

GO

INSERT INTO Jewlery ( Name, Material, Brand, Price, IsActive, ImgPth, Type)
VALUES
    (N'Glat Guld Ring', N'Guld', N'Nordic Atelier', 1299.00, 1, N'/images/ring1.png', 1),
    (N'Snoet Guld Ring', N'Guld', N'Nordic Atelier', 999.00, 1, N'/images/ring2.png', 1),
    (N'Klassisk Sølv Ring', N'Sølv', N'Kyst & Form', 749.00, 1, N'/images/ring3.png', 1),
    (N'Hamret Bred Sølv Ring', N'Sølv', N'Kyst & Form', 1149.00, 1, N'/images/ring4.png', 1),
    (N'Minimalistisk Ring med Sten', N'Guld', N'Lumen Jewelry', 1499.00, 1, N'/images/ring5.png', 1),
    (N'Børstet Sølv Ring', N'Sølv', N'Kyst & Form', 849.00, 1, N'/images/ring6.png', 1),
    (N'Tynd Guld Ring', N'Guld', N'Nordic Atelier', 699.00, 1, N'/images/ring7.png', 1),
    (N'Signetring i Sølv', N'Sølv', N'Lumen Jewelry', 1399.00, 1, N'/images/ring8.png', 1);

GO

INSERT INTO UserJewlery (UserId, JewleryId)
VALUES
    (1002, 1),
    (1002, 2),
    (1002, 3);

    --- Trines del i rækkefølge

    CREATE TABLE feed (
    postId INT IDENTITY(1,1) PRIMARY KEY,
    description VARCHAR(MAX), --Frihed til tekster længere end 255 tegn
    oprettelsesdato DATETIME2 NOT NULL, --Mere præcis date-info end datetime
    brugerId INT NOT NULL,
    CONSTRAINT FK_feed_Users FOREIGN KEY (brugerId) REFERENCES Users(Id)
);

CREATE TABLE Feedpostsmykke (
    postId INT NOT NULL,
    Jewleryid INT NOT NULL,
    
    -- Samlet PK, så det samme smykke ikke kan linkes dobbelt til det samme opslag
    PRIMARY KEY (postId, Jewleryid),
    
    -- Fremmednøgle der peger på feed-tabel
    CONSTRAINT FK_Feedpostsmykke_Feed FOREIGN KEY (postId) REFERENCES feed(postId),
    
    -- Fremmednøgle der peger på Jewlery-tabellen 
    CONSTRAINT FK_Feedpostsmykke_Jewlery FOREIGN KEY (Jewleryid) REFERENCES Jewlery(Jewleryid)
);

-- Mock data i feed-tabellen
-- OPRET BRUGER MED SAMME ID FØRST
INSERT INTO feed (description, oprettelsesdato, brugerId) VALUES
('Nyeste kollektion af håndlavede 18k guldringe er netop landet i værkstedet. Hvad synes I om detaljerne?', DATEADD(day, -5, GETDATE()), 2),
('Sneak peek på næste måneds store samarbejde med en af Danmarks største mode-influencere. Gør jer klar!', DATEADD(day, -4, GETDATE()), 3),
('Elsker processen med at forme det rå sølv om til fine, organiske former. Her er en lille smagsprøve på en ny halskæde.', DATEADD(day, -3, GETDATE()), 6),
('Husk at deltage i vores store konkurrence på Instagram, hvor du kan vinde dit yndlingssmykke fra det digitale skrin!', DATEADD(day, -3, GETDATE()), 7),
('Testing af ædelstene til et kommendeUnika-design. Safir eller smaragd? Hvad ville I vælge til et vedhæng?', DATEADD(day, -2, GETDATE()), 8),
('Behind the scenes fra gårsdagens photoshoot med de nye øreringe. Solen skinnede perfekt på diamanterne!', DATEADD(day, -1, GETDATE()), 9),
('Så blev den første prototype færdigpoleret og klar til godkendelse. Det her design har taget uger at perfektionere.', GETDATE(), 10);