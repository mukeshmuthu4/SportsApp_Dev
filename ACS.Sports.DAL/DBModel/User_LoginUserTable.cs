using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.Extension;
using Microsoft.EntityFrameworkCore;

namespace ACS.Sports.DAL.DBModel;

public partial class User_LoginUserTable : BaseEntityObject, IACSDBObject
{
    [Key]
    public int UserID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string UserName { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string Password { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string PasswordSalt { get; set; } = null!;

    [Column(TypeName = "smalldatetime")]
    public DateTime? LastLoggedInDate { get; set; }

    public bool? ChangePasswordAtNextLogin { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(250)]
    public string? PasswordQuestion { get; set; }

    [StringLength(250)]
    public string? PasswordAnswer { get; set; }

    public bool IsLockedOut { get; set; }

    public bool IsDisabled { get; set; }

    public bool IsApproved { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime CreatedDate { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? LastActivityDate { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? LastLoginDate { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? LastPasswordChangedDate { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? LastLockOutDate { get; set; }

    public int FailedPasswordAttemptCount { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? PasswordAttemptWindowStart { get; set; }

    public int? PasswordAnswerAttemptCount { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? PasswordAnswerAttemptWindowStart { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? LastLoginIPAddress { get; set; }

    public int? ApplicationID { get; set; }

    [StringLength(1000)]
    public string? UserComment { get; set; }

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<AgeGroupTable> AgeGroupTableCreatedByNavigation { get; set; } = new List<AgeGroupTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<AgeGroupTable> AgeGroupTableLastModifiedByNavigation { get; set; } = new List<AgeGroupTable>();

    [ForeignKey("ApplicationID")]
    [InverseProperty("User_LoginUserTable")]
    public virtual App_Applications? Application { get; set; }

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<CategoryTable> CategoryTableCreatedByNavigation { get; set; } = new List<CategoryTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<CategoryTable> CategoryTableLastModifiedByNavigation { get; set; } = new List<CategoryTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<CityStateTable> CityStateTableCreatedByNavigation { get; set; } = new List<CityStateTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<CityStateTable> CityStateTableLastModifiedByNavigation { get; set; } = new List<CityStateTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<CityTable> CityTableCreatedByNavigation { get; set; } = new List<CityTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<CityTable> CityTableLastModifiedByNavigation { get; set; } = new List<CityTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<CompetitionGamesLineItemTable> CompetitionGamesLineItemTableCreatedByNavigation { get; set; } = new List<CompetitionGamesLineItemTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<CompetitionGamesLineItemTable> CompetitionGamesLineItemTableLastModifiedByNavigation { get; set; } = new List<CompetitionGamesLineItemTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<CompetitionTable> CompetitionTableCreatedByNavigation { get; set; } = new List<CompetitionTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<CompetitionTable> CompetitionTableLastModifiedByNavigation { get; set; } = new List<CompetitionTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<CompetitionTypeTable> CompetitionTypeTableCreatedByNavigation { get; set; } = new List<CompetitionTypeTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<CompetitionTypeTable> CompetitionTypeTableLastModifiedByNavigation { get; set; } = new List<CompetitionTypeTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<DynamicTable> DynamicTableCreatedByNavigation { get; set; } = new List<DynamicTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<DynamicTable> DynamicTableLastModifiedByNavigation { get; set; } = new List<DynamicTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<GameTable> GameTableCreatedByNavigation { get; set; } = new List<GameTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<GameTable> GameTableLastModifiedByNavigation { get; set; } = new List<GameTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<GroupRightsTable> GroupRightsTableCreatedByNavigation { get; set; } = new List<GroupRightsTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<GroupRightsTable> GroupRightsTableLastModifiedByNavigation { get; set; } = new List<GroupRightsTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<GroupUsersTable> GroupUsersTableCreatedByNavigation { get; set; } = new List<GroupUsersTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<GroupUsersTable> GroupUsersTableLastModifiedByNavigation { get; set; } = new List<GroupUsersTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<GroupingTable> GroupingTableCreatedByNavigation { get; set; } = new List<GroupingTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<GroupingTable> GroupingTableLastModifiedByNavigation { get; set; } = new List<GroupingTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<MenuTable> MenuTableCreatedByNavigation { get; set; } = new List<MenuTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<MenuTable> MenuTableLastModifiedByNavigation { get; set; } = new List<MenuTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<ModuleTable> ModuleTableCreatedByNavigation { get; set; } = new List<ModuleTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<ModuleTable> ModuleTableLastModifiedByNavigation { get; set; } = new List<ModuleTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<ParticipantGamesLineItemTable> ParticipantGamesLineItemTableCreatedByNavigation { get; set; } = new List<ParticipantGamesLineItemTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<ParticipantGamesLineItemTable> ParticipantGamesLineItemTableLastModifiedByNavigation { get; set; } = new List<ParticipantGamesLineItemTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<ParticipantGroupTable> ParticipantGroupTableCreatedByNavigation { get; set; } = new List<ParticipantGroupTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<ParticipantGroupTable> ParticipantGroupTableLastModifiedByNavigation { get; set; } = new List<ParticipantGroupTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<ParticipantTable> ParticipantTableCreatedByNavigation { get; set; } = new List<ParticipantTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<ParticipantTable> ParticipantTableLastModifiedByNavigation { get; set; } = new List<ParticipantTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<ResultsTable> ResultsTableCreatedByNavigation { get; set; } = new List<ResultsTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<ResultsTable> ResultsTableLastModifiedByNavigation { get; set; } = new List<ResultsTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<SettingsTable> SettingsTableCreatedByNavigation { get; set; } = new List<SettingsTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<SettingsTable> SettingsTableLastModifiedByNavigation { get; set; } = new List<SettingsTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<SportsSettingsTable> SportsSettingsTableCreatedByNavigation { get; set; } = new List<SportsSettingsTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<SportsSettingsTable> SportsSettingsTableLastModifiedByNavigation { get; set; } = new List<SportsSettingsTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<StateTable> StateTableCreatedByNavigation { get; set; } = new List<StateTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<StateTable> StateTableLastModifiedByNavigation { get; set; } = new List<StateTable>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<UserGroupTable> UserGroupTableCreatedByNavigation { get; set; } = new List<UserGroupTable>();

    [InverseProperty("LastModifiedByNavigation")]
    public virtual ICollection<UserGroupTable> UserGroupTableLastModifiedByNavigation { get; set; } = new List<UserGroupTable>();

    [InverseProperty("User")]
    public virtual ICollection<User_UserRightTable> User_UserRightTable { get; set; } = new List<User_UserRightTable>();

/*
	#region Constructors

    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
    public User_LoginUserTable()
    {

    }

	/// <summary>
    /// Default constructor for User_LoginUserTable
    /// </summary>
    /// <param name="db"></param>
	public User_LoginUserTable(SportsAppV2Context _db)
	{
		
		InitializeProperties();

		_db.Add(this);
	}

	#endregion Constructors
*/

    #region Instance methods

	public override string GetPrimaryKeyFieldName()
	{
		return "UserID";
	}

	public override object GetPrimaryKeyValue()
	{
		return UserID;
	}

	internal override void BeforeSave(SportsAppV2Context db)
    {
		if(!string.IsNullOrEmpty(this.UserName)) this.UserName = this.UserName.Trim();
		if(!string.IsNullOrEmpty(this.Password)) this.Password = this.Password.Trim();
		if(!string.IsNullOrEmpty(this.PasswordSalt)) this.PasswordSalt = this.PasswordSalt.Trim();
		if(!string.IsNullOrEmpty(this.Email)) this.Email = this.Email.Trim();
		if(!string.IsNullOrEmpty(this.PasswordQuestion)) this.PasswordQuestion = this.PasswordQuestion.Trim();
		if(!string.IsNullOrEmpty(this.PasswordAnswer)) this.PasswordAnswer = this.PasswordAnswer.Trim();
		if(!string.IsNullOrEmpty(this.LastLoginIPAddress)) this.LastLoginIPAddress = this.LastLoginIPAddress.Trim();
		if(!string.IsNullOrEmpty(this.UserComment)) this.UserComment = this.UserComment.Trim();

		OnBeforeSave(db);

        base.BeforeSave(db);
    }

	public void Delete()
	{
		OnDelete();
	}

	#endregion Instance methods

    #region Static Methods

    public static User_LoginUserTable GetItem(SportsAppV2Context _db, int id)
    {
        return (from b in _db.User_LoginUserTable
                where b.UserID == id
                select b).FirstOrDefault();
    }

    public static IQueryable<User_LoginUserTable> GetAllItems(SportsAppV2Context _db , bool includeInactiveItems = false )
    {
        return (from b in _db.User_LoginUserTable select b);
    }

    public static IQueryable<User_LoginUserTable> GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = false)
    {
        return User_LoginUserTable.GetAllItems(_db, includeInactiveItems);
    }

    public static bool DeleteItem(SportsAppV2Context _db, int id)
    {
        var item = GetItem(_db, id);
        if (item != null)
        {
            item.Delete();
    		return true;
        }
    
    	return false;
    }
    
    #endregion Static Methods

    #region Partial Methods
	
	partial void InitializeProperties();
	partial void OnBeforeSave(SportsAppV2Context db);
	partial void OnDelete();

	#endregion Partial Methods

    protected override IQueryable GetAllItemsQuery(SportsAppV2Context _db)
    {
        return (from b in _db.User_LoginUserTable select b);
    }

    #region Interface Methods

    IQueryable<BaseEntityObject> IACSDBObject.GetAllItems(SportsAppV2Context _db, bool includeInactiveItems = true)
    {
        return User_LoginUserTable.GetAllItems(_db, includeInactiveItems);
    }

    IQueryable<BaseEntityObject> IACSDBObject.GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = true)
    {
        return User_LoginUserTable.GetAllUserItems(_db, userID, includeInactiveItems);
    }

    BaseEntityObject IACSDBObject.GetItemByID(SportsAppV2Context _db, long itemID)
    {
        return GetItem(_db, (int) itemID);
    }

    bool IACSDBObject.DeleteObject()
    {
        this.Delete();

        return true;
    }

    #endregion Interface Methods
}
