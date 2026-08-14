-- SQL script to create CourseSections table used by the application
-- Run this against the same database configured in SIMS.Web (appsettings). Example:
-- 1) Open SSMS or Azure Data Studio connected to the app database
-- 2) Execute this script

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CourseSections]') AND type in (N'U'))
BEGIN
	CREATE TABLE [dbo].[CourseSections] (
		[Id] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [PK_CourseSections] PRIMARY KEY,
		[CourseId] UNIQUEIDENTIFIER NOT NULL,
		[SemesterId] UNIQUEIDENTIFIER NOT NULL,
		[AssignedFacultyId] UNIQUEIDENTIFIER NULL,
		[CreatedAt] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
		[UpdatedAt] DATETIME2 NULL,
		[IsDeleted] BIT NOT NULL DEFAULT 0
	);

	-- Indexes
	CREATE INDEX IX_CourseSections_CourseId ON [dbo].[CourseSections]([CourseId]);
	CREATE INDEX IX_CourseSections_SemesterId ON [dbo].[CourseSections]([SemesterId]);
	CREATE INDEX IX_CourseSections_AssignedFacultyId ON [dbo].[CourseSections]([AssignedFacultyId]);

	-- Foreign keys (ensure referenced tables exist)
	IF EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Courses]') AND type = N'U')
	BEGIN
		ALTER TABLE [dbo].[CourseSections] ADD CONSTRAINT FK_CourseSections_Courses FOREIGN KEY (CourseId) REFERENCES [dbo].[Courses](Id) ON DELETE NO ACTION;
	END

	IF EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Semesters]') AND type = N'U')
	BEGIN
		ALTER TABLE [dbo].[CourseSections] ADD CONSTRAINT FK_CourseSections_Semesters FOREIGN KEY (SemesterId) REFERENCES [dbo].[Semesters](Id) ON DELETE NO ACTION;
	END

	IF EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Faculties]') AND type = N'U')
	BEGIN
		ALTER TABLE [dbo].[CourseSections] ADD CONSTRAINT FK_CourseSections_Faculties FOREIGN KEY (AssignedFacultyId) REFERENCES [dbo].[Faculties](Id) ON DELETE SET NULL;
	END
END
ELSE
BEGIN
	PRINT 'Table [dbo].[CourseSections] already exists. Skipping creation.';
END
