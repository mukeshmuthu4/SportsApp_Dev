if not exists(select ApplicationName from APP_APPLICATIONS where ApplicationName='Sports')
Begin
Insert into APP_APPLICATIONS(ApplicationName,Description)Values('Sports','Sports')
END
go

if not exists(select Status from StatusTable where Status='Active')
Begin
Insert into StatusTable(StatusID,Status)Values(5,'Active')
END
go
If not exists(select Status from StatusTable where Status='Inactive')
Begin
Insert into StatusTable(StatusID,Status)Values(50,'Inactive')
END
go
If not exists(select Status from StatusTable where Status='Deleted')
Begin
Insert into StatusTable(StatusID,Status)Values(100,'Deleted')
END
go



If not exists(select UserName from USER_LOGINUSERTABLE where UserName='Admin')
Begin
INSERT INTO USER_LOGINUSERTABLE(  USERNAME, PASSWORD, PASSWORDSALT, LASTLOGGEDINDATE, CHANGEPASSWORDATNEXTLOGIN, EMAIL, PASSWORDQUESTION, PASSWORDANSWER,
ISLOCKEDOUT, ISDISABLED, ISAPPROVED, CREATEDDATE, LASTACTIVITYDATE, LASTLOGINDATE, LASTPASSWORDCHANGEDDATE, LASTLOCKOUTDATE, FAILEDPASSWORDATTEMPTCOUNT,
PasswordAttemptWindowStart, PasswordAnswerAttemptCount, PasswordAnswerAttemptWindowStart, LASTLOGINIPADDRESS, APPLICATIONID, USERCOMMENT)
Values('Admin','TbCdFiAFDlwngDn2cFO0oR9BTVc=','fIdUH9Pz71AW4S1BGQDIemBGqOg=',null,1,null,null,null,0,0,1,GETDATE(),GETDATE(),GETDATE(),null,null,3,null,null,
null,null,1,null);
End
go

If not exists(SELECT PERSONCODE V_count FROM PERSONTABLE WHERE PERSONCODE='Admin')
Begin
INSERT INTO PERSONTABLE( PersonID,PERSONCODE,PersonFirstName,PersonLastName, STATUSID,Culture,UserTypeID)
Values((select UserID from USER_LOGINUSERTABLE where UserName='Admin'),'Admin','Admin','Admin',5,'en-GB',1);
End
go

If not exists(select SettingName from SportsSettingsTable where SettingName='Inactive')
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

If not exists(select case when COUNT(*)= 0 then null else 0 end from DynamicTable)
Begin
insert into DynamicTable (DisplayText,Value,ID,StatusID,CreatedBy)
Select DisplayText,value, ID,5,1 from SportsApp.dbo.Hi5_tblDynamicMst
END
go