-- Mock data i user-tabellen til feed
INSERT INTO Users (FirstName, LastName, Username, Password, Email, PhoneNumber, UserRole)
VALUES
    ('Anders', 'Møller', 'admin_anders', 'Admin1234!', 'anders@smykkeskrin.dk', '11223344', 1),
    ('Freja', 'Lindqvist', 'freja_design', 'Vip1234!', 'freja@guldsmed.dk', '22334455', 0),
    ('Kasper', 'Vestergaard', 'kasper_guld', 'Vip1234!', 'kasper@smykkekunst.dk', '33445566', 0),
    ('Sofie', 'Hansen', 'sofie_h', 'Bruger1234!', 'sofie@mail.dk', '44556677', 2),
    ('Emma', 'Nielsen', 'emma_n', 'Bruger1234!', 'emma@mail.dk', NULL, 2),
    ('Oliver', 'Møller', 'oliver_style', 'HypeKing99#', 'oliver@mollerstyle.dk', '30987654', 0),
    ('Iben', 'Vang', 'vang_guld', 'GoldSmith2026$', 'iben@vangguld.dk', '40112233', 0),
    ('Cecilie', 'Holm', 'holm_jewels', 'CecilieHolm*88', 'cecilie@holmjewels.dk', '50667788', 0),
    ('Clara', 'Jensen', 'clara_sparkle', 'SparkleClara!1', 'clara@clarajensen.dk', '60554433', 0),
    ('Hannah', 'Bruun', 'bruun_haandvaerk', 'HannahBruun#2', 'hannah@bruunhaandvaerk.dk', '70889900', 0);


INSERT INTO feed (description, CreatedOn, UserId,ImagePath) VALUES
('Nyeste kollektion af håndlavede 18k guldringe er netop landet i værkstedet. Hvad synes I om detaljerne?', DATEADD(day, -5, GETDATE()), 2),
('Sneak peek på næste måneds store samarbejde med en af Danmarks største mode-influencere. Gør jer klar!', DATEADD(day, -4, GETDATE()), 3),
('Elsker processen med at forme det rå sølv om til fine, organiske former. Her er en lille smagsprøve på en ny halskæde.', DATEADD(day, -3, GETDATE()), 6),
('Husk at deltage i vores store konkurrence på Instagram, hvor du kan vinde dit yndlingssmykke fra det digitale skrin!', DATEADD(day, -3, GETDATE()), 7),
('Testing af ædelstene til et kommendeUnika-design. Safir eller smaragd? Hvad ville I vælge til et vedhæng?', DATEADD(day, -2, GETDATE()), 8),
('Behind the scenes fra gårsdagens photoshoot med de nye øreringe. Solen skinnede perfekt på diamanterne!', DATEADD(day, -1, GETDATE()), 9),
('Så blev den første prototype færdigpoleret og klar til godkendelse. Det her design har taget uger at perfektionere.', GETDATE(), 10);
