USE SchoolVotingDB;
GO

-- School Voting System Database Setup Script

-- Create database if it doesn't exist (Optional, user might do this manually)
-- CREATE DATABASE SchoolVotingDB;
-- GO
-- USE SchoolVotingDB;
-- GO

-- Users table (for both admin and voters)
CREATE TABLE Users (
    UserID      INT PRIMARY KEY IDENTITY,
    Username    VARCHAR(50) UNIQUE NOT NULL,
    Password    VARCHAR(255) NOT NULL,  -- store hashed
    FullName    VARCHAR(100),
    Role        VARCHAR(10) NOT NULL,   -- 'Admin' or 'Voter'
    StudentID   VARCHAR(20),            -- for voters
    Grade       VARCHAR(20),
    IsActive    BIT DEFAULT 1,
    IsDeleted   BIT DEFAULT 0          -- soft-delete flag
);

-- Elections table
CREATE TABLE Elections (
    ElectionID   INT PRIMARY KEY IDENTITY,
    Title        VARCHAR(100) NOT NULL,
    Description  VARCHAR(500),
    StartDate    DATETIME,
    EndDate      DATETIME,
    Status       VARCHAR(20) DEFAULT 'Pending' -- Pending/Active/Closed
);

-- Positions table
CREATE TABLE Positions (
    PositionID   INT PRIMARY KEY IDENTITY,
    ElectionID   INT FOREIGN KEY REFERENCES Elections(ElectionID),
    PositionName VARCHAR(100),
    MaxVotes     INT DEFAULT 1
);

-- Candidates table
CREATE TABLE Candidates (
    CandidateID  INT PRIMARY KEY IDENTITY,
    PositionID   INT FOREIGN KEY REFERENCES Positions(PositionID),
    FullName     VARCHAR(100),
    Grade        VARCHAR(20),
    Section      VARCHAR(20),
    Platform     VARCHAR(500),
    PhotoPath    VARCHAR(255)
);

-- Votes table
CREATE TABLE Votes (
    VoteID       INT PRIMARY KEY IDENTITY,
    ElectionID   INT FOREIGN KEY REFERENCES Elections(ElectionID),
    VoterID      INT FOREIGN KEY REFERENCES Users(UserID),
    CandidateID  INT FOREIGN KEY REFERENCES Candidates(CandidateID),
    PositionID   INT FOREIGN KEY REFERENCES Positions(PositionID),
    VotedAt      DATETIME DEFAULT GETDATE()
);

-- VoterLog table (to prevent double voting)
CREATE TABLE VoterLog (
    LogID        INT PRIMARY KEY IDENTITY,
    ElectionID   INT FOREIGN KEY REFERENCES Elections(ElectionID),
    VoterID      INT FOREIGN KEY REFERENCES Users(UserID),
    HasVoted     BIT DEFAULT 0,
    VotedAt      DATETIME
);

-- Insert a default admin user (Password: admin123 hashed with SHA256)
-- 'admin123' SHA256: 240be518fabd2724ddb6f0403f3d558f1ca8eac5061138392095f95015b6d768
INSERT INTO Users (Username, Password, FullName, Role, IsActive)
VALUES ('admin', '240be518fabd2724ddb6f0403f3d558f1ca8eac5061138392095f95015b6d768', 'System Administrator', 'Admin', 1);

-- Election History table (archived/deleted elections)
CREATE TABLE ElectionHistory (
    HistoryID   INT PRIMARY KEY IDENTITY,
    ElectionID  INT,
    Title       VARCHAR(100),
    Description VARCHAR(500),
    StartDate   DATETIME,
    EndDate     DATETIME,
    Status      VARCHAR(20),
    DeletedAt   DATETIME DEFAULT GETDATE(),
    DeletedBy   VARCHAR(50)
);
