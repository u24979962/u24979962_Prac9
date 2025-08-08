Use master 
Go

Create Database [MemberNames]
Go

Use [MemberNames]
Go

Set ansi_nulls on
Go 
Set Quoted_Identifier on 
Go

Create table [dbo].[Name](
[ID] [int] Identity(1,1) not null,
[Name] [varchar] (200) not null, 
[Club_Name] [varchar] (200) not null, 
[Age] [int] default(0) not null, 
[Fee] [varchar] (10) not null, 
Constraint [PK_Name] Primary key clustered 
( [ID] Asc )
with (Pad_Index = off, Statistics_Norecompute = off, Ignore_DUP_KEY = off, Allow_Row_Locks = on, Allow_Page_Locks = on) On [Primary])
On [Primary]
Go

Set Identity_Insert [dbo].[Name] on
Insert [dbo].[Name] ([ID], [Name], [Club_Name], [Age], [Fee]) Values (1, N'Josh','Boxing', 23, 'R400')
Insert [dbo].[Name] ([ID], [Name], [Club_Name], [Age], [Fee]) Values (2, N'Luke', 'Social Club', 34, 'R340')
Insert [dbo].[Name] ([ID], [Name], [Club_Name], [Age], [Fee]) Values (3, N'Shaun', 'Karate', 20, 'R350')
Insert [dbo].[Name] ([ID], [Name], [Club_Name], [Age], [Fee]) Values (4, N'Josh', 'Boxing', 16, 'R400')
Insert [dbo].[Name] ([ID], [Name], [Club_Name], [Age], [Fee]) Values (5, N'Lou', 'Karate', 24, 'R350')
Insert [dbo].[Name] ([ID], [Name], [Club_Name], [Age], [Fee]) Values (6, N'Mike', 'Boxing', 32, 'R400')
Set Identity_Insert [dbo].[Name] off
Use master 
Go
Alter database [MemberNames] Set Read_Write
Go
Select * from [MemberNames].[dbo].[Name]