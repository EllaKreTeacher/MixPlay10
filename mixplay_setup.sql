-- MixPlay — creates the whole database with sample data.
-- In MySQL Workbench: File > Open SQL Script > this file > run (the lightning button).

DROP DATABASE IF EXISTS mixplay;
CREATE DATABASE mixplay;
USE mixplay;

-- Users: UNIQUE stops two users with the same name or email
CREATE TABLE Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserName VARCHAR(20) NOT NULL UNIQUE,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Password VARCHAR(50) NOT NULL,
    IsAdmin BOOLEAN NOT NULL DEFAULT FALSE
);

-- Songs: Cover is the image file name in wwwroot/images
CREATE TABLE Songs (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Title VARCHAR(100) NOT NULL,
    Artist VARCHAR(100) NOT NULL,
    Seconds INT NOT NULL,
    Cover VARCHAR(100) NOT NULL DEFAULT 'no-cover.png',
    Likes INT NOT NULL DEFAULT 0
);

-- Comments: linked to Users and to Songs with foreign keys.
-- ON DELETE CASCADE: deleting a user or a song deletes their comments too.
CREATE TABLE Comments (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    SongId INT NOT NULL,
    UserId INT NOT NULL,
    Text VARCHAR(200) NOT NULL,
    Created DATETIME NOT NULL,
    FOREIGN KEY (SongId) REFERENCES Songs(Id) ON DELETE CASCADE,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);

INSERT INTO Users (UserName, Email, Password, IsAdmin) VALUES
    ('admin', 'admin@school.com', 'admin123', TRUE),
    ('noa', 'noa@mail.com', 'noa2026', FALSE),
    ('dana', 'dana@mail.com', 'dana99', FALSE);

INSERT INTO Songs (Title, Artist, Seconds, Cover) VALUES
    ('Imagine', 'John Lennon', 183, 'imagine.png'),
    ('Halo', 'Beyonce', 261, 'halo.png'),
    ('Yellow', 'Coldplay', 269, 'yellow.png'),
    ('Fix You', 'Coldplay', 295, 'fix-you.png');

INSERT INTO Comments (SongId, UserId, Text, Created) VALUES
    (2, 2, 'Great song!', '2026-11-20 18:30:00'),
    (2, 3, 'My favorite', '2026-11-21 09:15:00'),
    (3, 3, 'Classic', '2026-11-22 20:00:00');
