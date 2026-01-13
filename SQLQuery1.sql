/* =======================
   USERS
   ======================= */
CREATE TABLE Users (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    EmailAddress NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

/* =======================
   ROLES
   ======================= */
CREATE TABLE Roles (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE
);

/* =======================
   USER ROLES (M:N)
   ======================= */
CREATE TABLE UserRoles (
    UserId INT NOT NULL,
    RoleId INT NOT NULL,

    CONSTRAINT PK_UserRoles PRIMARY KEY (UserId, RoleId),

    CONSTRAINT FK_UserRoles_Users
        FOREIGN KEY (UserId) REFERENCES Users(Id)
        ON DELETE CASCADE,

    CONSTRAINT FK_UserRoles_Roles
        FOREIGN KEY (RoleId) REFERENCES Roles(Id)
        ON DELETE CASCADE
);

/* =======================
   REFRESH JWT
   ======================= */
CREATE TABLE RefreshJWT (
    Id INT IDENTITY PRIMARY KEY,
    UserId INT NOT NULL,
    TokenHash NVARCHAR(255) NOT NULL,
    ExpiresAt DATETIME2 NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    RevokedAt DATETIME2 NULL,

    CONSTRAINT FK_RefreshJWT_Users
        FOREIGN KEY (UserId) REFERENCES Users(Id)
        ON DELETE CASCADE
);

CREATE INDEX IX_RefreshJWT_TokenHash
ON RefreshJWT (TokenHash);

/* =======================
   LISTINGS
   ======================= */
CREATE TABLE Listings (
    Id INT IDENTITY PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    Location NVARCHAR(200) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Host INT NOT NULL,
    Size INT NOT NULL,
    Available BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT FK_Listings_Host
        FOREIGN KEY (Host) REFERENCES Users(Id)
);

/* =======================
   COHOSTS
   ======================= */
CREATE TABLE Cohosts (
    Id INT IDENTITY PRIMARY KEY,
    HostId INT NOT NULL,
    UserId INT NOT NULL,

    CONSTRAINT FK_Cohosts_Host
        FOREIGN KEY (HostId) REFERENCES Users(Id),

    CONSTRAINT FK_Cohosts_User
        FOREIGN KEY (UserId) REFERENCES Users(Id),

    CONSTRAINT UQ_Cohost UNIQUE (HostId, UserId)
);

/* =======================
   BOOKINGS
   ======================= */
CREATE TABLE Bookings (
    Id INT IDENTITY PRIMARY KEY,
    ListingId INT NOT NULL,
    UserId INT NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    Status NVARCHAR(50) NOT NULL,

    CONSTRAINT FK_Bookings_Listings
        FOREIGN KEY (ListingId) REFERENCES Listings(Id),

    CONSTRAINT FK_Bookings_Users
        FOREIGN KEY (UserId) REFERENCES Users(Id),

    CONSTRAINT CK_Bookings_DateRange
        CHECK (EndDate > StartDate)
);

CREATE INDEX IX_Bookings_UserId ON Bookings(UserId);
CREATE INDEX IX_Bookings_ListingId ON Bookings(ListingId);

/* =======================
   CONVERSATIONS
   ======================= */
CREATE TABLE Conversations (
    Id INT IDENTITY PRIMARY KEY,
    ListingId INT NOT NULL,

    CONSTRAINT FK_Conversations_Listings
        FOREIGN KEY (ListingId) REFERENCES Listings(Id)
);

/* =======================
   MESSAGES
   ======================= */
CREATE TABLE Messages (
    Id INT IDENTITY PRIMARY KEY,
    ConversationId INT NOT NULL,
    UserId INT NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),

    CONSTRAINT FK_Messages_Conversations
        FOREIGN KEY (ConversationId) REFERENCES Conversations(Id)
        ON DELETE CASCADE,

    CONSTRAINT FK_Messages_Users
        FOREIGN KEY (UserId) REFERENCES Users(Id)
);

CREATE INDEX IX_Messages_ConversationId
ON Messages (ConversationId);
