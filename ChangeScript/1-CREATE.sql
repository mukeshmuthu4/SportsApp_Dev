IF (object_id('App_Applications', 'U') is  null) begin
CREATE TABLE App_Applications(
	         ApplicationID int IDENTITY(1,1) NOT NULL PRIMARY KEY,
	         ApplicationName nvarchar(150) NOT NULL,
             Description nvarchar(250) NULL,
)EndIF (object_id('User_LoginUserTable', 'U') is  null) begin CREATE TABLE User_LoginUserTable(
	          UserID int IDENTITY(1,1) NOT NULL PRIMARY KEY,
	          UserName varchar(50) NOT NULL,
	          Password varchar(250) NOT NULL,
	          PasswordSalt varchar(250) NOT NULL,
	          LastLoggedInDate smalldatetime NULL,
	          ChangePasswordAtNextLogin bit NULL,
	          Email varchar(250) NULL,
	          PasswordQuestion nvarchar(250) NULL,
	          PasswordAnswer nvarchar(250) NULL,
	          IsLockedOut bit NOT NULL,
	          IsDisabled bit NOT NULL,
	          IsApproved bit NOT NULL,
	          CreatedDate smalldatetime NOT NULL DEFAULT (getdate()),
	          LastActivityDate smalldatetime NULL,
	          LastLoginDate smalldatetime NULL,
	          LastPasswordChangedDate smalldatetime NULL,
	          LastLockOutDate smalldatetime NULL,
	          FailedPasswordAttemptCount int NOT NULL DEFAULT ((3)),
	          PasswordAttemptWindowStart smalldatetime NULL,
	          PasswordAnswerAttemptCount int NULL,
	          PasswordAnswerAttemptWindowStart smalldatetime NULL,
	          LastLoginIPAddress varchar(250) NULL,
	          ApplicationID int NULL REFERENCES App_Applications(ApplicationID),
	          UserComment nvarchar(1000) NULL,
)
End 

IF (object_id('StatusTable', 'U') is  null) beginCREATE TABLE StatusTable(
	         StatusID int NOT NULL  PRIMARY KEY,
	         Status nvarchar(250) NULL,
 )
 End 

IF (object_id('PersonTable', 'U') is  null) begin
 CREATE TABLE PersonTable(
	          PersonID int NOT NULL  Primary Key,
	          PersonCode nvarchar(100) NOT NULL,
	          PersonFirstName nvarchar(100) NOT NULL,
	          PersonLastName nvarchar(100) NOT NULL,
	          PersonFirstNameLanguageTwo nvarchar(200) NULL,
	          PersonLastNameLanguageTwo nvarchar(200) NULL,
	          EmailID varchar(200) NULL,
	          DOJ datetime NULL,
	          Gender char(1) NOT NULL DEFAULT ('M'),
	          Culture nvarchar(50) NOT NULL,
	          UserTypeID int NOT NULL,
	          MobileNo nvarchar(100) NULL,
	          WhatsAppMobileNo nvarchar(100) NULL,
	          StatusID int NOT NULL DEFAULT ((5))  REFERENCES StatusTable(StatusID),
	          Attribute1 nvarchar(400) NULL,
	          Attribute2 nvarchar(400) NULL,
	          Attribute3 nvarchar(400) NULL,
	          Attribute4 nvarchar(400) NULL,
	          Attribute5 nvarchar(400) NULL,
	          Attribute6 nvarchar(400) NULL,
	          Attribute7 nvarchar(400) NULL,
	          Attribute8 nvarchar(400) NULL,
	          Attribute9 nvarchar(400) NULL,
	          Attribute10 nvarchar(400) NULL,
	          Attribute11 nvarchar(400) NULL,
	          Attribute12 nvarchar(400) NULL,
	          Attribute13 nvarchar(400) NULL,
	          Attribute14 nvarchar(400) NULL,
	          Attribute15 nvarchar(400) NULL,
	          Attribute16 nvarchar(400) NULL
 )
 End



 IF (object_id('User_RightGroupTable', 'U') is  null) begin CREATE TABLE User_RightGroupTable(
	          RightGroupID int IDENTITY(1,1) NOT NULL  PRIMARY KEY,
	          ParentRightGroupID int NULL,
	          RightGroupName varchar(50) NOT NULL,
	          RightGroupDesc varchar(50) NULL,
 )
 End IF (object_id('User_RightTable', 'U') is  null) begin CREATE TABLE User_RightTable(
	          RightID int IDENTITY(1,1) NOT NULL  PRIMARY KEY,
	          RightName varchar(50) NOT NULL,
	          RightDescription nvarchar(250) NULL,
	          ValueType int NOT NULL,
	          DisplayRight bit NOT NULL,
	          RightGroupID int NULL REFERENCES User_RightGroupTable(RightGroupID),
	          IsActive bit NOT NULL DEFAULT ((1)),
	          IsDeleted bit NOT NULL DEFAULT ((0)),
 )
 End

  IF (object_id('User_MenuTable', 'U') is  null) begin
 CREATE TABLE User_MenuTable(
	          MenuID int IDENTITY(1,1) NOT NULL Primary KEy,
	          MenuName varchar(100) NOT NULL,
	          RightID int NULL  REFERENCES User_RightTable(RightID),
	          TargetObject varchar(250) NULL,
	          ParentMenuID int not null REFERENCES User_MenuTable(MenuID),
	          OrderNo smallint NOT NULL,
	          Image varchar(250) NULL,
	          ShortCutKeys varchar(50) NULL,
	          ModuleID int NULL,
	          Attribute1 nvarchar(400) NULL,
	          ParentTransactionID int NULL,
	          ParentTransactionType varchar(250) NULL,
 )
 End

IF (object_id('User_UserRightTable', 'U') is  null) beginCREATE TABLE User_UserRightTable(
	         UserRightID int IDENTITY(1,1) NOT NULL  PRIMARY KEY,
	         UserID int NOT NULL REFERENCES User_LoginUserTable(UserID),
	         RightID int NOT NULL REFERENCES User_RightTable(RightID),
	         RightValue varchar(10) NOT NULL,
 )
 End

IF (object_id('SportsSettingsTable', 'U') is  null) beginCREATE TABLE SportsSettingsTable(	         SportsSettingsID int IDENTITY(1,1) NOT NULL PRIMARY KEY,	         SettingName varchar(100)NOT NULL,			 Value varchar(100) NOT NULL,			 StatusID int not null  REFERENCES StatusTable(StatusID),	         CreatedBy int not null   REFERENCES User_LoginUserTable(UserID),	         CreatedDateTime SmallDatetime not null default getdate(), 	         LastModifiedBy int null REFERENCES User_LoginUserTable(UserID),	         LastModifiedDateTime SmallDateTime NULL,) End If not exists(select SettingName from SportsSettingsTable where SettingName='Inactive')
Begin
insert into SportsSettingsTable (SettingName,Value,StatusID,CreatedBy)
values('CutOfDate','2/13/2023',5,1)
END
go

If not exists(select SettingName from SportsSettingsTable where SettingName='Inactive')
Begin
insert into SportsSettingsTable (SettingName,Value,StatusID,CreatedBy)
values('GamesAllowed','3',5,1)
END
go

If not exists(select SettingName from SportsSettingsTable where SettingName='Inactive')
Begin
insert into SportsSettingsTable (SettingName,Value,StatusID,CreatedBy)
values('Default','58',5,1)
END
go

If not exists(select SettingName from SportsSettingsTable where SettingName='Inactive')
Begin
insert into SportsSettingsTable (SettingName,Value,StatusID,CreatedBy)
values('Max Participants','2',5,1)
END
go

If not exists(select SettingName from SportsSettingsTable where SettingName='Inactive')
Begin
insert into SportsSettingsTable (SettingName,Value,StatusID,CreatedBy)
values('Position 1','5',5,1)
END
go

If not exists(select SettingName from SportsSettingsTable where SettingName='Inactive')
Begin
insert into SportsSettingsTable (SettingName,Value,StatusID,CreatedBy)
values('Position 2','3',5,1)
END
go

If not exists(select SettingName from SportsSettingsTable where SettingName='Inactive')
Begin
insert into SportsSettingsTable (SettingName,Value,StatusID,CreatedBy)
values('Position 3','1',5,1)
END
go

If not exists(select SettingName from SportsSettingsTable where SettingName='Inactive')
Begin
insert into SportsSettingsTable (SettingName,Value,StatusID,CreatedBy)
values('Position 4','6',5,1)
END
go

If not exists(select SettingName from SportsSettingsTable where SettingName='Inactive')
Begin
insert into SportsSettingsTable (SettingName,Value,StatusID,CreatedBy)
values('Position 5','5',5,1)
END
go

If not exists(select SettingName from SportsSettingsTable where SettingName='Inactive')
Begin
insert into SportsSettingsTable (SettingName,Value,StatusID,CreatedBy)
values('Position 6','1',5,1)
END
go








IF (object_id('CompetitionTypeTable', 'U') is  null) beginCREATE TABLE CompetitionTypeTable(
             CompetitionTypeID tinyint IDENTITY(1,1) NOT NULL PRIMARY KEY,
	         CompetitionName varchar(100) NOT NULL,	         StatusID int not null  REFERENCES StatusTable(StatusID),	         CreatedBy int not null  REFERENCES User_LoginUserTable(UserID),	         CreatedDateTime SmallDatetime not null default getdate(), 	         LastModifiedBy int NULL  REFERENCES User_LoginUserTable(UserID),	         LastModifiedDateTime SmallDateTime NULL,
)
End 
IF (object_id('CompetitionTable', 'U') is  null) beginCREATE TABLE CompetitionTable(
             CompetitionID smallint IDENTITY(1,1) NOT NULL PRIMARY KEY,
	         CompetitionCode varchar(200) NOT NULL,
	         CompetitionName varchar(200) NOT NULL,
	         StartDate smalldatetime NULL,
	         EndDate smalldatetime NULL,
	         CompetitionTypeID tinyint NULL  REFERENCES CompetitionTypeTable(CompetitionTypeID),
			 StatusID int not null   REFERENCES StatusTable(StatusID),	         CreatedBy int not null   REFERENCES User_LoginUserTable(UserID),	         CreatedDateTime SmallDatetime not null default getdate(), 	         LastModifiedBy int null  REFERENCES User_LoginUserTable(UserID),	         LastModifiedDateTime SmallDateTime NULL,
)
End 

IF (object_id('GameTable', 'U') is  null) begin
CREATE TABLE GameTable(
	         GameID smallint IDENTITY(1,1) NOT NULL PRIMARY KEY,
	         GameCode varchar(100) NOT NULL,
	         GameName varchar(200) NOT NULL,
	         ResultType varchar(50) NOT NULL CONSTRAINT DF_GameTable_ResultType DEFAULT ('T'),
	         GameResultCardType char(1) NULL,
	         IsRelay bit NOT NULL CONSTRAINT DF_GameTable_IsRelay DEFAULT ((0)),
	         IsManualPosition bit NOT NULL CONSTRAINT DF_GameTable_IsManualPosition DEFAULT ((1)),
			 StatusID int not null   REFERENCES StatusTable(StatusID),	         CreatedBy int not null   REFERENCES User_LoginUserTable(UserID),	         CreatedDateTime SmallDatetime not null default getdate(), 	         LastModifiedBy int null  REFERENCES User_LoginUserTable(UserID),	         LastModifiedDateTime SmallDateTime NULL,
)
End 

IF (object_id('AgeGroupTable', 'U') is  null) begin
CREATE TABLE AgeGroupTable(
	         AgeGroupID smallint IDENTITY(1,1) NOT NULL PRIMARY KEY,
	         AgeGroupName varchar(100) NOT NULL,
	         StartAge smallint NOT NULL,
	         EndAge smallint NOT NULL,
	         CodePrefix varchar(100) NOT NULL,
	         NumberFormat varchar(100) NOT NULL CONSTRAINT DF_AgeGroupTable_NumberFormat DEFAULT ('00'),
	         LastUsedNoM smallint NOT NULL  CONSTRAINT DF_AgeGroupTable_LastUsedNo  DEFAULT ((0)),
	         LastUsedNoF smallint NOT NULL CONSTRAINT DF_AgeGroupTable_LastUsedNoF DEFAULT ((0)),
			 StatusID int not null  REFERENCES StatusTable(StatusID),	         CreatedBy int not null  REFERENCES User_LoginUserTable(UserID),	         CreatedDateTime SmallDatetime not null default getdate(), 	         LastModifiedBy int null REFERENCES User_LoginUserTable(UserID),	         LastModifiedDateTime SmallDateTime NULL,
)
End 




IF (object_id('ParticipantTable', 'U') is  null) begin
CREATE TABLE ParticipantTable(
	         ParticipantID int IDENTITY(1,1) NOT NULL PRIMARY KEY,
	         ParticipantCode varchar(200) NOT NULL,
	         ParticipantName varchar(200) NOT NULL,
	         FatherName varchar(200) NULL,
	         GroupID smallint NULL,
	         DOB smalldatetime NOT NULL,
	         Gender varchar(100) NULL,
	         MobileNo varchar(100) NULL,
	         Address1 varchar(200) NULL,
	         Address2 [varchar](200) NULL,
	         Area varchar(200) NULL,
	         City varchar(200) NULL,
	         State varchar(200) NULL,
	         Country varchar(200) NULL,
	         CompetitionID smallint NULL  REFERENCES CompetitionTable (CompetitionID),
	         CreatedDate smalldatetime NOT NULL CONSTRAINT DF_ParticipantTable_CreatedDate DEFAULT (getdate()),
	         School varchar(200) NULL,
	         StandardName varchar(200) NULL,
	         AdmissionNo varchar(200) NULL,
	         PhotoNo varchar(200) NULL,
			 StatusID int not null   REFERENCES StatusTable(StatusID),	         CreatedBy int not null  REFERENCES User_LoginUserTable(UserID),	         CreatedDateTime SmallDatetime not null default getdate(), 	         LastModifiedBy int null  REFERENCES User_LoginUserTable(UserID),	         LastModifiedDateTime SmallDateTime NULL,
 )
 End 
  Alter table ParticipantTable
Drop column City

 Alter table ParticipantTable
Drop column State

ALTER TABLE ParticipantTable
Add CityID int CONSTRAINT FK_ParticipantTable_CityID FOREIGN KEY(CityID)
	REFERENCES CityTable (CityID) 

	ALTER TABLE ParticipantTable
Add StateID int CONSTRAINT FK_ParticipantTable_StateID FOREIGN KEY(StateID)
	REFERENCES StateTable (StateID)



IF (object_id('ResultsTable', 'U') is  null) beginCREATE TABLE ResultsTable(
             ResultID int IDENTITY(1,1) NOT NULL PRIMARY KEY,
	         CompatitionID smallint NULL   REFERENCES competitionTable (CompetitionID),
	         GameID smallint NULL  REFERENCES GameTable (GameID) ,
	         AgeGroupID smallint NULL  REFERENCES AgeGroupTable (AgeGroupID) ,
	         Gender varchar(50) NULL,
	         ParticipantID int NULL  REFERENCES ParticipantTable (ParticipantID) ,
	         Position tinyint NULL,
	         Data varchar(100) NULL,
	         Time datetime NULL,
	         MSecond int NULL,
	         BipNo varchar(100) NULL,
	         EventDate smalldatetime NOT NULL DEFAULT getdate(),
	         PreviousRecord varchar(50) NULL,
	         CertificateNo varchar(50) NULL,
			 StatusID int not null   REFERENCES StatusTable(StatusID),	         CreatedBy int not null  REFERENCES User_LoginUserTable(UserID),	         CreatedDateTime SmallDatetime not null default getdate(), 	         LastModifiedBy int null  REFERENCES User_LoginUserTable(UserID),	         LastModifiedDateTime SmallDateTime NULL,
)
End 


IF (object_id('ParticipantGamesLineItemTable', 'U') is  null) begin
CREATE TABLE ParticipantGamesLineItemTable(
	         ParticipantGameLineItemID int IDENTITY(1,1) NOT NULL  PRIMARY KEY,
	         ParticipantID int NOT NULL  REFERENCES ParticipantTable (ParticipantID),
	         GameID smallint NOT NULL  REFERENCES GameTable (GameID),
			 StatusID int not null  REFERENCES StatusTable(StatusID),	         CreatedBy int not null  REFERENCES User_LoginUserTable(UserID),	         CreatedDateTime SmallDatetime not null default getdate(), 	         LastModifiedBy int null REFERENCES User_LoginUserTable(UserID),	         LastModifiedDateTime SmallDateTime NULL,
)
End 


IF (object_id('ParticipantGroupTable', 'U') is  null) begin
CREATE TABLE ParticipantGroupTable(
	         ParticipantGroupID [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	         CompetitionID smallint NOT NULL  REFERENCES competitionTable (CompetitionID),
	         Gender varchar(100) NOT NULL,
	         AgeGroupID smallint NOT NULL  REFERENCES AgeGroupTable (AgeGroupID),
	         GameID smallint NOT NULL  REFERENCES GameTable (GameID),
	         ParticipantGroupNo varchar(50) NULL,
			 StatusID int not null  REFERENCES StatusTable(StatusID),	         CreatedBy int not null  REFERENCES User_LoginUserTable(UserID),	         CreatedDateTime SmallDatetime not null default getdate(), 	         LastModifiedBy int null  REFERENCES User_LoginUserTable(UserID),	         LastModifiedDateTime SmallDateTime NULL,
)
End 


IF (object_id('ParticipantGroupLineItemTable', 'U') is  null) begin
CREATE TABLE ParticipantGroupLineItemTable(
	         ParticipantGroupLineItemID int IDENTITY(1,1) NOT NULL,
	         ParticipantGroupID int NOT NULL  REFERENCES ParticipantGroupTable (ParticipantGroupID),
	         ParticipantID int NOT NULL  REFERENCES ParticipantTable (ParticipantID),
			 StatusID int not null   REFERENCES StatusTable(StatusID),	         CreatedBy int not null  REFERENCES User_LoginUserTable(UserID),	         CreatedDateTime SmallDatetime not null default getdate(), 	         LastModifiedBy int null REFERENCES User_LoginUserTable(UserID),	         LastModifiedDateTime SmallDateTime NULL,
)
End 


--mohan
IF (OBJECT_ID('CityTable', 'U') IS NULL)BEGIN    CREATE TABLE CityTable (                 CityID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,                 CityName VARCHAR(100) NULL,                 CityShortName VARCHAR(10) NULL,                 StatusID int not null   REFERENCES StatusTable(StatusID),	             CreatedBy int not null   REFERENCES User_LoginUserTable(UserID),	             CreatedDateTime SmallDatetime not null default getdate(), 	             LastModifiedBy int null   REFERENCES User_LoginUserTable(UserID),	             LastModifiedDateTime SmallDateTime NULL,                          )ENDIF (OBJECT_ID('CityStateTable', 'U') IS NULL)BEGIN    CREATE TABLE  CityStateTable(	              CityStateID smallint IDENTITY(1,1) NOT NULL PRIMARY KEY,	              CityStateName varchar(100) NULL,	              CityStateShortName varchar(10) NULL,                  StatusID int not null   REFERENCES StatusTable(StatusID),	              CreatedBy int not null   REFERENCES User_LoginUserTable(UserID),	              CreatedDateTime SmallDatetime not null default getdate(), 	              LastModifiedBy int null  REFERENCES User_LoginUserTable(UserID),	              LastModifiedDateTime SmallDateTime NULL,        )ENDIF (OBJECT_ID('DynamicTable', 'U') IS NULL)BEGIN    CREATE TABLE  DynamicTable(	              DynamicID int IDENTITY(1,1) NOT NULL PRIMARY KEY,	              DisplayText varchar(100) NULL,	              Value varchar(5) NULL,                  StatusID int not null REFERENCES  StatusTable(StatusID),	              CreatedBy int not null   REFERENCES User_LoginUserTable(UserID),	              CreatedDateTime SmallDatetime not null default getdate(), 	              LastModifiedBy int null  REFERENCES User_LoginUserTable(UserID),	              LastModifiedDateTime SmallDateTime NULL,            )ENDIF (OBJECT_ID('GroupRightsTable', 'U') IS NULL)BEGIN    CREATE TABLE  GroupRightsTable(	              GroupRightsID int IDENTITY(1,1) NOT NULL PRIMARY KEY,	              MenuID smallint NOT NULL,	              Allowed bit NULL DEFAULT ((0)),	              StatusID int not null   REFERENCES StatusTable(StatusID),	              CreatedBy int not null   REFERENCES User_LoginUserTable(UserID),	              CreatedDateTime SmallDatetime not null default getdate(), 	              LastModifiedBy int null  REFERENCES User_LoginUserTable(UserID),	              LastModifiedDateTime SmallDateTime NULL,            )ENDIF (OBJECT_ID('GroupUsersTable', 'U') IS NULL)BEGIN    CREATE TABLE  GroupUsersTable(	              GroupUsersID int IDENTITY(1,1) NOT NULL PRIMARY KEY,	              StatusID int not null   REFERENCES StatusTable(StatusID),	              CreatedBy int not null   REFERENCES User_LoginUserTable(UserID),	              CreatedDateTime SmallDatetime not null default getdate(), 	              LastModifiedBy int null  REFERENCES User_LoginUserTable(UserID),	              LastModifiedDateTime SmallDateTime NULL,            )ENDIF (OBJECT_ID('SettingsTable', 'U') IS NULL)BEGIN    CREATE TABLE  SettingsTable(	              SettingsID int IDENTITY(1,1) NOT NULL PRIMARY KEY,		          SettingsCode varchar(20) NULL,	              Prefix varchar(10) NULL,	              Suffix varchar(10) NULL,	              NumberFormat varchar(10) NULL,	              LastUsedNo smallint NULL,	              TableName varchar(20) NULL,                  StatusID int not null  REFERENCES StatusTable(StatusID),	              CreatedBy int not null  REFERENCES User_LoginUserTable(UserID),	              CreatedDateTime SmallDatetime not null default getdate(), 	              LastModifiedBy int null REFERENCES User_LoginUserTable(UserID),	              LastModifiedDateTime SmallDateTime NULL,            )ENDIF (OBJECT_ID('StateTable', 'U') IS NULL)BEGIN    CREATE TABLE  StateTable(	              StateID int IDENTITY(1,1) NOT NULL PRIMARY KEY ,		          StateName varchar(100) NOT NULL,                  StateShortName varchar(100) NULL,                  MaxParticipants tinyint NOT NULL DEFAULT (2),                  StatusID int not null   REFERENCES StatusTable(StatusID),	              CreatedBy int not null REFERENCES User_LoginUserTable(UserID),	              CreatedDateTime SmallDatetime not null default getdate(), 	              LastModifiedBy int null REFERENCES User_LoginUserTable(UserID),	              LastModifiedDateTime SmallDateTime NULL,            )ENDIF (OBJECT_ID('UserGroupTable', 'U') IS NULL)BEGIN    CREATE TABLE UserGroupTable(	             UserGroupID int IDENTITY(1,1) NOT NULL PRIMARY KEY ,		         UserGroupName varchar(100) NOT NULL,                 Description varchar(500) NULL,                 Status char(1) NOT NULL DEFAULT ('A'),                 StatusID int not null REFERENCES StatusTable(StatusID),	             CreatedBy int not null  REFERENCES User_LoginUserTable(UserID),	             CreatedDateTime SmallDatetime not null default getdate(), 	             LastModifiedBy int null  REFERENCES User_LoginUserTable(UserID),	             LastModifiedDateTime SmallDateTime NULL,            )END--IF (OBJECT_ID('ImportDataTable', 'U') IS NULL)--BEGIN--    CREATE TABLE ImportDataTable(--	             ImportDataID int IDENTITY(1,1) NOT NULL PRIMARY KEY ,--		         Country varchar(50) NULL,--                 State varchar(250) NULL,--                 Name varchar(250) NULL,--	             DOB smalldatetime NULL,--	             Age varchar(50) NULL,--	             Sex varchar(50) NULL,--	             Game1 varchar(50) NULL,--	             Game2 varchar(50) NULL,--	             Game3 varchar(50) NULL,--	             GameID1 int NULL,--	             GameID2 int NULL,--	             GameID3 int NULL,--	             ParticipantCode varchar(50) NOT NULL,--	             ParticipantID int  NOT NULL,--	             GroupID int NULL,--                 StatusID int not null REFERENCES StatusTable(StatusID),--	             CreatedBy int not null  REFERENCES User_LoginUserTable(UserID),--	             CreatedDateTime SmallDatetime not null default getdate(), --	             LastModifiedBy int null REFERENCES User_LoginUserTable(UserID),--	             LastModifiedDateTime SmallDateTime NULL,        --    )--ENDIF (OBJECT_ID('CategoryTable', 'U') IS NULL)BEGIN    CREATE TABLE CategoryTable(	             CategoryID int IDENTITY(1,1) NOT NULL PRIMARY KEY ,		         Description varchar(25) NULL,                 StatusID int not null REFERENCES StatusTable(StatusID),	             CreatedBy int not null REFERENCES User_LoginUserTable(UserID),	             CreatedDateTime SmallDatetime not null default getdate(), 	             LastModifiedBy int null REFERENCES User_LoginUserTable(UserID),	             LastModifiedDateTime SmallDateTime NULL,            )ENDIF (OBJECT_ID('CompetitionGamesLineItemTable', 'U') IS NULL)BEGIN    CREATE TABLE CompetitionGamesLineItemTable(	             CompetitionGamesLineItemID int IDENTITY(1,1) NOT NULL PRIMARY KEY ,		         CompetitionID smallint NOT NULL,	             GameID smallint NOT NULL,	             GameDate smalldatetime NOT NULL,		         StatusID int not null REFERENCES StatusTable(StatusID),	             CreatedBy int not null REFERENCES User_LoginUserTable(UserID),	             CreatedDateTime SmallDatetime not null default getdate(), 	             LastModifiedBy int null REFERENCES User_LoginUserTable(UserID),	             LastModifiedDateTime SmallDateTime NULL,            )ENDIF (OBJECT_ID('GroupingTable', 'U') IS NULL)BEGIN    CREATE TABLE GroupingTable(	             GroupingID int IDENTITY(1,1) NOT NULL PRIMARY KEY ,		         Rights sql_variant NULL,		         StatusID int not null REFERENCES StatusTable(StatusID),	             CreatedBy int not null REFERENCES User_LoginUserTable(UserID),	             CreatedDateTime SmallDatetime not null default getdate(), 	             LastModifiedBy int null REFERENCES User_LoginUserTable(UserID),	             LastModifiedDateTime SmallDateTime NULL,            )ENDIF (OBJECT_ID('MenuTable', 'U') IS NULL)BEGIN    CREATE TABLE MenuTable(	             MenuID int IDENTITY(1,1) NOT NULL PRIMARY KEY ,		         MenuName varchar(50) NOT NULL,	             Shortcut varchar(20) NULL,	             ModuleID smallint NULL,	             ParentID smallint NULL,	             CategoryID smallint NULL,	             ShowinToolbox char(1) NULL DEFAULT ('N'),	             Category varchar(20) NULL,	             Image varchar(20) NULL,		         StatusID int not null REFERENCES StatusTable(StatusID),	             CreatedBy int not null REFERENCES User_LoginUserTable(UserID),	             CreatedDateTime SmallDatetime not null default getdate(), 	             LastModifiedBy int null REFERENCES User_LoginUserTable(UserID),	             LastModifiedDateTime SmallDateTime NULL,            )ENDIF (OBJECT_ID('ModuleTable', 'U') IS NULL)BEGIN    CREATE TABLE ModuleTable(	             ModuleID int IDENTITY(1,1) NOT NULL PRIMARY KEY ,	             ModuleName varchar (250) NULL,	             ParentID smallint NULL,		         StatusID int not null REFERENCES StatusTable(StatusID),	             CreatedBy int not null REFERENCES User_LoginUserTable(UserID),	             CreatedDateTime SmallDatetime not null default getdate(), 	             LastModifiedBy int null REFERENCES User_LoginUserTable(UserID),	             LastModifiedDateTime SmallDateTime NULL,            )END