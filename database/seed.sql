-- Optional Sample Seed Data for Student Management
USE [damdom];
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students ([Name], [Age], [Department], [Class])
    VALUES
        (N'Aarav Nair',      20, N'Computer Science',        N'B.Tech S5'),
        (N'Meera Menon',     19, N'Electronics',             N'B.Tech S3'),
        (N'Rohan Verma',     21, N'Mechanical Engineering',  N'B.Tech S7'),
        (N'Ananya Pillai',   20, N'Information Technology',  N'B.Tech S5'),
        (N'Karthik Sharma',  22, N'Civil Engineering',       N'B.Tech S8');
END;
GO
