CREATE TABLE feed (
    postId INT IDENTITY(1,1) PRIMARY KEY,
    Description VARCHAR(MAX) NULL, --Frihed til tekster længere end 255 tegn
    CreatedOn DATETIME2 NOT NULL,  --Mere præcis date-info end datetime
    UserId INT NOT NULL,
    ImagePath NVARCHAR(MAX) NULL,
    CONSTRAINT FK_feed_Users FOREIGN KEY (UserId) REFERENCES Users(Id)
);