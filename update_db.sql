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
GO

ALTER TABLE [Users] ADD [PremiumExpiryDate] datetime2 NULL;
GO

ALTER TABLE [Users] ADD [PremiumPackageId] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [StudentProfiles] ADD [ProfileViews] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [JobPosts] ADD [IsPremiumJob] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260708050130_PremiumLogic', N'8.0.2');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [PremiumOrders] (
    [Id] int NOT NULL IDENTITY,
    [OrderCode] nvarchar(max) NOT NULL,
    [UserId] int NOT NULL,
    [PackageId] int NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ApprovedAt] datetime2 NULL,
    CONSTRAINT [PK_PremiumOrders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PremiumOrders_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_PremiumOrders_UserId] ON [PremiumOrders] ([UserId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260708051512_AddPremiumOrders', N'8.0.2');
GO

COMMIT;
GO

