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
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE TABLE [EventDisciplines] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [Label] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EventDisciplines] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE TABLE [EventTypes] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [Label] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EventTypes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE TABLE [SkiAreasTypes] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NULL,
        [Label] nvarchar(max) NULL,
        CONSTRAINT [PK_SkiAreasTypes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(128) NOT NULL,
        [ProviderKey] nvarchar(128) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(128) NOT NULL,
        [Name] nvarchar(128) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE TABLE [SkiAreas] (
        [SkiAreaId] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [CreateDate] datetime2 NULL,
        [Address] nvarchar(max) NULL,
        [City] nvarchar(max) NULL,
        [State] nvarchar(max) NULL,
        [Zip] nvarchar(max) NOT NULL,
        [Url] nvarchar(max) NULL,
        [SkiAreaTypeID] int NOT NULL,
        [SkiAreaTypeName] nvarchar(max) NULL,
        CONSTRAINT [PK_SkiAreas] PRIMARY KEY ([SkiAreaId]),
        CONSTRAINT [FK_SkiAreas_SkiAreasTypes_SkiAreaTypeID] FOREIGN KEY ([SkiAreaTypeID]) REFERENCES [SkiAreasTypes] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE TABLE [SkiEvents] (
        [EventId] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [SubName] nvarchar(max) NOT NULL,
        [CreateDate] datetime2 NOT NULL,
        [Date] date NOT NULL,
        [StartTime] time NOT NULL,
        [EventDisciplineId] int NOT NULL,
        [EventTypeId] int NOT NULL,
        [SkiAreaId] int NOT NULL,
        [Comments] nvarchar(max) NULL,
        CONSTRAINT [PK_SkiEvents] PRIMARY KEY ([EventId]),
        CONSTRAINT [FK_SkiEvents_EventDisciplines_EventDisciplineId] FOREIGN KEY ([EventDisciplineId]) REFERENCES [EventDisciplines] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_SkiEvents_EventTypes_EventTypeId] FOREIGN KEY ([EventTypeId]) REFERENCES [EventTypes] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_SkiEvents_SkiAreas_SkiAreaId] FOREIGN KEY ([SkiAreaId]) REFERENCES [SkiAreas] ([SkiAreaId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE INDEX [IX_SkiAreas_SkiAreaTypeID] ON [SkiAreas] ([SkiAreaTypeID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE INDEX [IX_SkiEvents_EventDisciplineId] ON [SkiEvents] ([EventDisciplineId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE INDEX [IX_SkiEvents_EventTypeId] ON [SkiEvents] ([EventTypeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    CREATE INDEX [IX_SkiEvents_SkiAreaId] ON [SkiEvents] ([SkiAreaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827131315_initial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240827131315_initial', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827140035_Migration 2'
)
BEGIN
    ALTER TABLE [SkiEvents] ADD [SkiAreaTypesId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827140035_Migration 2'
)
BEGIN
    CREATE INDEX [IX_SkiEvents_SkiAreaTypesId] ON [SkiEvents] ([SkiAreaTypesId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827140035_Migration 2'
)
BEGIN
    ALTER TABLE [SkiEvents] ADD CONSTRAINT [FK_SkiEvents_SkiAreasTypes_SkiAreaTypesId] FOREIGN KEY ([SkiAreaTypesId]) REFERENCES [SkiAreasTypes] ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240827140035_Migration 2'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240827140035_Migration 2', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240830222746_8-30-3024'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240830222746_8-30-3024', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240910180943_LogWaxRequesttoDB'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240910180943_LogWaxRequesttoDB', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240910181501_LogWaxRequesttoDB_2'
)
BEGIN
    CREATE TABLE [EventQueryLog] (
        [id] int NOT NULL IDENTITY,
        [IPAddress] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [EventID] int NOT NULL,
        [EventName] nvarchar(max) NOT NULL,
        [SubName] nvarchar(max) NOT NULL,
        [EventDate] nvarchar(max) NOT NULL,
        [EventTime] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EventQueryLog] PRIMARY KEY ([id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240910181501_LogWaxRequesttoDB_2'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240910181501_LogWaxRequesttoDB_2', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240910183714_LogWaxRequesttoDB_3'
)
BEGIN
    ALTER TABLE [EventQueryLog] ADD [SkiAreaName] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240910183714_LogWaxRequesttoDB_3'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240910183714_LogWaxRequesttoDB_3', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240910212718_LogWaxRequesttoDB_4'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EventQueryLog]') AND [c].[name] = N'EventTime');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [EventQueryLog] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [EventQueryLog] ALTER COLUMN [EventTime] time NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240910212718_LogWaxRequesttoDB_4'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EventQueryLog]') AND [c].[name] = N'EventDate');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [EventQueryLog] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [EventQueryLog] ALTER COLUMN [EventDate] date NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240910212718_LogWaxRequesttoDB_4'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240910212718_LogWaxRequesttoDB_4', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240911123729_GeoCodeDB-1'
)
BEGIN
    CREATE TABLE [GeoCode] (
        [Id] int NOT NULL IDENTITY,
        [ZipCode] nvarchar(5) NOT NULL,
        [Latitude] decimal(9,5) NOT NULL,
        [Longitude] decimal(9,5) NOT NULL,
        [City] nvarchar(max) NOT NULL,
        [StateNameShort] nvarchar(2) NOT NULL,
        [StateNameFull] nvarchar(40) NOT NULL,
        [TimeZone] nvarchar(40) NOT NULL,
        CONSTRAINT [PK_GeoCode] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240911123729_GeoCodeDB-1'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240911123729_GeoCodeDB-1', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240926194951_9-26-2024'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240926194951_9-26-2024', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240926201237_9-26-2024-2'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240926201237_9-26-2024-2', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240926220048_9-26-2024-4'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240926220048_9-26-2024-4', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240926223641_9-26-2024-5'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240926223641_9-26-2024-5', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240927210525_resultcache'
)
BEGIN
    CREATE TABLE [ResultsCache] (
        [CacheId] int NOT NULL IDENTITY,
        [ResultsJson] nvarchar(max) NOT NULL,
        [InsertDate] datetime2 NOT NULL,
        [EventID] int NOT NULL,
        [City] nvarchar(50) NOT NULL,
        [State] nvarchar(2) NOT NULL,
        [ZipCode] nvarchar(5) NOT NULL,
        CONSTRAINT [PK_ResultsCache] PRIMARY KEY ([CacheId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240927210525_resultcache'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240927210525_resultcache', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240928144044_add-searchdate'
)
BEGIN
    ALTER TABLE [EventQueryLog] ADD [SearchDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240928144044_add-searchdate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240928144044_add-searchdate', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240928144744_add-searchdate2'
)
BEGIN
    DECLARE @var2 nvarchar(max);
    SELECT @var2 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EventQueryLog]') AND [c].[name] = N'SearchDate');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [EventQueryLog] DROP CONSTRAINT ' + @var2 + ';');
    ALTER TABLE [EventQueryLog] DROP COLUMN [SearchDate];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240928144744_add-searchdate2'
)
BEGIN
    ALTER TABLE [ResultsCache] ADD [SearchDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240928144744_add-searchdate2'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240928144744_add-searchdate2', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930151750_SkiArea-Lookupdetails'
)
BEGIN
    ALTER TABLE [SkiAreas] ADD [Country] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930151750_SkiArea-Lookupdetails'
)
BEGIN
    ALTER TABLE [SkiAreas] ADD [TimeZone] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930151750_SkiArea-Lookupdetails'
)
BEGIN
    ALTER TABLE [SkiAreas] ADD [WXStation] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930151750_SkiArea-Lookupdetails'
)
BEGIN
    DECLARE @var3 nvarchar(max);
    SELECT @var3 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ResultsCache]') AND [c].[name] = N'ZipCode');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [ResultsCache] DROP CONSTRAINT ' + @var3 + ';');
    ALTER TABLE [ResultsCache] ALTER COLUMN [ZipCode] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930151750_SkiArea-Lookupdetails'
)
BEGIN
    DECLARE @var4 nvarchar(max);
    SELECT @var4 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ResultsCache]') AND [c].[name] = N'State');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [ResultsCache] DROP CONSTRAINT ' + @var4 + ';');
    ALTER TABLE [ResultsCache] ALTER COLUMN [State] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930151750_SkiArea-Lookupdetails'
)
BEGIN
    DECLARE @var5 nvarchar(max);
    SELECT @var5 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ResultsCache]') AND [c].[name] = N'ResultsJson');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [ResultsCache] DROP CONSTRAINT ' + @var5 + ';');
    ALTER TABLE [ResultsCache] ALTER COLUMN [ResultsJson] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930151750_SkiArea-Lookupdetails'
)
BEGIN
    DECLARE @var6 nvarchar(max);
    SELECT @var6 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ResultsCache]') AND [c].[name] = N'EventID');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [ResultsCache] DROP CONSTRAINT ' + @var6 + ';');
    ALTER TABLE [ResultsCache] ALTER COLUMN [EventID] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930151750_SkiArea-Lookupdetails'
)
BEGIN
    DECLARE @var7 nvarchar(max);
    SELECT @var7 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ResultsCache]') AND [c].[name] = N'City');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [ResultsCache] DROP CONSTRAINT ' + @var7 + ';');
    ALTER TABLE [ResultsCache] ALTER COLUMN [City] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930151750_SkiArea-Lookupdetails'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240930151750_SkiArea-Lookupdetails', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930163358_SkiArea-Lookupdetails2'
)
BEGIN
    ALTER TABLE [SkiAreas] ADD [Latitude] decimal(9,5) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930163358_SkiArea-Lookupdetails2'
)
BEGIN
    ALTER TABLE [SkiAreas] ADD [Longitude] decimal(9,5) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930163358_SkiArea-Lookupdetails2'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240930163358_SkiArea-Lookupdetails2', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930175223_SkiArea-Lookupdetails3'
)
BEGIN
    DECLARE @var8 nvarchar(max);
    SELECT @var8 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GeoCode]') AND [c].[name] = N'StateNameShort');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [GeoCode] DROP CONSTRAINT ' + @var8 + ';');
    ALTER TABLE [GeoCode] ALTER COLUMN [StateNameShort] nvarchar(2) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930175223_SkiArea-Lookupdetails3'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240930175223_SkiArea-Lookupdetails3', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20240930192339_SkiArea-Lookupdetails4'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240930192339_SkiArea-Lookupdetails4', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241001111659_10-1-2024'
)
BEGIN
    DECLARE @var9 nvarchar(max);
    SELECT @var9 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SkiAreas]') AND [c].[name] = N'WXStation');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [SkiAreas] DROP CONSTRAINT ' + @var9 + ';');
    EXEC(N'UPDATE [SkiAreas] SET [WXStation] = N'''' WHERE [WXStation] IS NULL');
    ALTER TABLE [SkiAreas] ALTER COLUMN [WXStation] nvarchar(max) NOT NULL;
    ALTER TABLE [SkiAreas] ADD DEFAULT N'' FOR [WXStation];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241001111659_10-1-2024'
)
BEGIN
    ALTER TABLE [SkiAreas] ADD [WXOffice] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241001111659_10-1-2024'
)
BEGIN
    ALTER TABLE [GeoCode] ADD [WXOffice] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241001111659_10-1-2024'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241001111659_10-1-2024', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241001113911_10-1-2024-2'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241001113911_10-1-2024-2', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241001115025_10-1-2024-3'
)
BEGIN
    IF COL_LENGTH(N'GeoCode', N'WXStation') IS NULL ALTER TABLE [GeoCode] ADD [WXStation] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241001115025_10-1-2024-3'
)
BEGIN
    DECLARE @var10 nvarchar(max);
    SELECT @var10 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GeoCode]') AND [c].[name] = N'WXStation');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [GeoCode] DROP CONSTRAINT ' + @var10 + ';');
    ALTER TABLE [GeoCode] ALTER COLUMN [WXStation] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241001115025_10-1-2024-3'
)
BEGIN
    DECLARE @var11 nvarchar(max);
    SELECT @var11 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GeoCode]') AND [c].[name] = N'WXOffice');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [GeoCode] DROP CONSTRAINT ' + @var11 + ';');
    ALTER TABLE [GeoCode] ALTER COLUMN [WXOffice] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241001115025_10-1-2024-3'
)
BEGIN
    DECLARE @var12 nvarchar(max);
    SELECT @var12 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GeoCode]') AND [c].[name] = N'TimeZone');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [GeoCode] DROP CONSTRAINT ' + @var12 + ';');
    ALTER TABLE [GeoCode] ALTER COLUMN [TimeZone] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241001115025_10-1-2024-3'
)
BEGIN
    DECLARE @var13 nvarchar(max);
    SELECT @var13 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GeoCode]') AND [c].[name] = N'Longitude');
    IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [GeoCode] DROP CONSTRAINT ' + @var13 + ';');
    ALTER TABLE [GeoCode] ALTER COLUMN [Longitude] decimal(9,5) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241001115025_10-1-2024-3'
)
BEGIN
    DECLARE @var14 nvarchar(max);
    SELECT @var14 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[GeoCode]') AND [c].[name] = N'Latitude');
    IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [GeoCode] DROP CONSTRAINT ' + @var14 + ';');
    ALTER TABLE [GeoCode] ALTER COLUMN [Latitude] decimal(9,5) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241001115025_10-1-2024-3'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241001115025_10-1-2024-3', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241003152937_10-3-2024'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241003152937_10-3-2024', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113205306_11-13-2024'
)
BEGIN
    CREATE TABLE [SkiShopModel] (
        [ShopId] int NOT NULL IDENTITY,
        [CreateDate] datetime2 NULL,
        [ShopName] nvarchar(max) NOT NULL,
        [Type] int NOT NULL,
        [Address1] nvarchar(max) NOT NULL,
        [Address2] nvarchar(max) NOT NULL,
        [City] nvarchar(max) NOT NULL,
        [StateShort] nvarchar(max) NOT NULL,
        [Zip] nvarchar(max) NOT NULL,
        [Country] nvarchar(max) NOT NULL,
        [Phonenumber] nvarchar(max) NOT NULL,
        [EmailAddress] nvarchar(max) NOT NULL,
        [Url] nvarchar(max) NULL,
        [Latitude] decimal(9,5) NOT NULL,
        [Longitude] decimal(9,5) NOT NULL,
        [Logoimage] varbinary(max) NULL,
        CONSTRAINT [PK_SkiShopModel] PRIMARY KEY ([ShopId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113205306_11-13-2024'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241113205306_11-13-2024', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113214440_11-13-2024-2'
)
BEGIN
    ALTER TABLE [SkiShopModel] DROP CONSTRAINT [PK_SkiShopModel];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113214440_11-13-2024-2'
)
BEGIN
    EXEC sp_rename N'[SkiShopModel]', N'SkiShop', 'OBJECT';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113214440_11-13-2024-2'
)
BEGIN
    DECLARE @var15 nvarchar(max);
    SELECT @var15 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SkiShop]') AND [c].[name] = N'Zip');
    IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [SkiShop] DROP CONSTRAINT ' + @var15 + ';');
    ALTER TABLE [SkiShop] ALTER COLUMN [Zip] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113214440_11-13-2024-2'
)
BEGIN
    DECLARE @var16 nvarchar(max);
    SELECT @var16 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SkiShop]') AND [c].[name] = N'StateShort');
    IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [SkiShop] DROP CONSTRAINT ' + @var16 + ';');
    ALTER TABLE [SkiShop] ALTER COLUMN [StateShort] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113214440_11-13-2024-2'
)
BEGIN
    DECLARE @var17 nvarchar(max);
    SELECT @var17 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SkiShop]') AND [c].[name] = N'Phonenumber');
    IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [SkiShop] DROP CONSTRAINT ' + @var17 + ';');
    ALTER TABLE [SkiShop] ALTER COLUMN [Phonenumber] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113214440_11-13-2024-2'
)
BEGIN
    DECLARE @var18 nvarchar(max);
    SELECT @var18 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SkiShop]') AND [c].[name] = N'Longitude');
    IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [SkiShop] DROP CONSTRAINT ' + @var18 + ';');
    ALTER TABLE [SkiShop] ALTER COLUMN [Longitude] decimal(9,5) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113214440_11-13-2024-2'
)
BEGIN
    DECLARE @var19 nvarchar(max);
    SELECT @var19 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SkiShop]') AND [c].[name] = N'Latitude');
    IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [SkiShop] DROP CONSTRAINT ' + @var19 + ';');
    ALTER TABLE [SkiShop] ALTER COLUMN [Latitude] decimal(9,5) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113214440_11-13-2024-2'
)
BEGIN
    DECLARE @var20 nvarchar(max);
    SELECT @var20 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SkiShop]') AND [c].[name] = N'EmailAddress');
    IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [SkiShop] DROP CONSTRAINT ' + @var20 + ';');
    ALTER TABLE [SkiShop] ALTER COLUMN [EmailAddress] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113214440_11-13-2024-2'
)
BEGIN
    DECLARE @var21 nvarchar(max);
    SELECT @var21 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SkiShop]') AND [c].[name] = N'Country');
    IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [SkiShop] DROP CONSTRAINT ' + @var21 + ';');
    ALTER TABLE [SkiShop] ALTER COLUMN [Country] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113214440_11-13-2024-2'
)
BEGIN
    DECLARE @var22 nvarchar(max);
    SELECT @var22 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SkiShop]') AND [c].[name] = N'City');
    IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [SkiShop] DROP CONSTRAINT ' + @var22 + ';');
    ALTER TABLE [SkiShop] ALTER COLUMN [City] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113214440_11-13-2024-2'
)
BEGIN
    DECLARE @var23 nvarchar(max);
    SELECT @var23 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SkiShop]') AND [c].[name] = N'Address2');
    IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [SkiShop] DROP CONSTRAINT ' + @var23 + ';');
    ALTER TABLE [SkiShop] ALTER COLUMN [Address2] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113214440_11-13-2024-2'
)
BEGIN
    DECLARE @var24 nvarchar(max);
    SELECT @var24 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SkiShop]') AND [c].[name] = N'Address1');
    IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [SkiShop] DROP CONSTRAINT ' + @var24 + ';');
    ALTER TABLE [SkiShop] ALTER COLUMN [Address1] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113214440_11-13-2024-2'
)
BEGIN
    ALTER TABLE [SkiShop] ADD CONSTRAINT [PK_SkiShop] PRIMARY KEY ([ShopId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241113214440_11-13-2024-2'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241113214440_11-13-2024-2', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241114204300_11-14-2024-1'
)
BEGIN
    ALTER TABLE [SkiShop] ADD [LogoImageContentType] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241114204300_11-14-2024-1'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241114204300_11-14-2024-1', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241114212157_11-14-2024-2'
)
BEGIN
    EXEC sp_rename N'[SkiShop].[Logoimage]', N'LogoImage', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241114212157_11-14-2024-2'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241114212157_11-14-2024-2', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241115151417_11-15-2024-1'
)
BEGIN
    DECLARE @var25 nvarchar(max);
    SELECT @var25 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SkiShop]') AND [c].[name] = N'LogoImageContentType');
    IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [SkiShop] DROP CONSTRAINT ' + @var25 + ';');
    ALTER TABLE [SkiShop] ALTER COLUMN [LogoImageContentType] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241115151417_11-15-2024-1'
)
BEGIN
    ALTER TABLE [SkiShop] ADD [ShopIdGuid] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241115151417_11-15-2024-1'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241115151417_11-15-2024-1', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241115194359_11-15-2024-2'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241115194359_11-15-2024-2', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241116184655_11-16-2024-1'
)
BEGIN
    ALTER TABLE [SkiShop] ADD [EventDistance] int NOT NULL DEFAULT 75;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241116184655_11-16-2024-1'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241116184655_11-16-2024-1', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241116190801_11-16-2024-2'
)
BEGIN
    ALTER TABLE [SkiAreas] ADD [SkiAreaGuid] uniqueidentifier NULL DEFAULT '1a444094-b80d-4eb9-8786-d7f1a454cbb5';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241116190801_11-16-2024-2'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241116190801_11-16-2024-2', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241117112031_11-17-2024-1'
)
BEGIN
    ALTER TABLE [SkiEvents] ADD [EventGuid] uniqueidentifier NOT NULL DEFAULT '31af724f-cdfd-44ee-a7f7-059af4f2e085';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20241117112031_11-17-2024-1'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241117112031_11-17-2024-1', N'10.0.15');
END;

COMMIT;
GO

