using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.Extension;
using Microsoft.EntityFrameworkCore;

namespace ACS.Sports.DAL.DBModel;

public partial class StatusTable : BaseEntityObject, IACSDBObject
{
    [Key]
    [DisplayName("Status")]
    public int StatusID { get; set; }

    [StringLength(250)]
    public string? Status { get; set; }

    [InverseProperty("Status")]
    public virtual ICollection<AgeGroupTable> AgeGroupTable { get; set; } = new List<AgeGroupTable>();

    [InverseProperty("Status")]
    public virtual ICollection<CategoryTable> CategoryTable { get; set; } = new List<CategoryTable>();

    [InverseProperty("Status")]
    public virtual ICollection<CityStateTable> CityStateTable { get; set; } = new List<CityStateTable>();

    [InverseProperty("Status")]
    public virtual ICollection<CityTable> CityTable { get; set; } = new List<CityTable>();

    [InverseProperty("Status")]
    public virtual ICollection<CompetitionGamesLineItemTable> CompetitionGamesLineItemTable { get; set; } = new List<CompetitionGamesLineItemTable>();

    [InverseProperty("Status")]
    public virtual ICollection<CompetitionTable> CompetitionTable { get; set; } = new List<CompetitionTable>();

    [InverseProperty("Status")]
    public virtual ICollection<CompetitionTypeTable> CompetitionTypeTable { get; set; } = new List<CompetitionTypeTable>();

    [InverseProperty("Status")]
    public virtual ICollection<DynamicTable> DynamicTable { get; set; } = new List<DynamicTable>();

    [InverseProperty("Status")]
    public virtual ICollection<GameTable> GameTable { get; set; } = new List<GameTable>();

    [InverseProperty("Status")]
    public virtual ICollection<GroupRightsTable> GroupRightsTable { get; set; } = new List<GroupRightsTable>();

    [InverseProperty("Status")]
    public virtual ICollection<GroupUsersTable> GroupUsersTable { get; set; } = new List<GroupUsersTable>();

    [InverseProperty("Status")]
    public virtual ICollection<GroupingTable> GroupingTable { get; set; } = new List<GroupingTable>();

    [InverseProperty("Status")]
    public virtual ICollection<MenuTable> MenuTable { get; set; } = new List<MenuTable>();

    [InverseProperty("Status")]
    public virtual ICollection<ModuleTable> ModuleTable { get; set; } = new List<ModuleTable>();

    [InverseProperty("Status")]
    public virtual ICollection<ParticipantGamesLineItemTable> ParticipantGamesLineItemTable { get; set; } = new List<ParticipantGamesLineItemTable>();

    [InverseProperty("Status")]
    public virtual ICollection<ParticipantGroupTable> ParticipantGroupTable { get; set; } = new List<ParticipantGroupTable>();

    [InverseProperty("Status")]
    public virtual ICollection<ParticipantTable> ParticipantTable { get; set; } = new List<ParticipantTable>();

    [InverseProperty("Status")]
    public virtual ICollection<PersonTable> PersonTable { get; set; } = new List<PersonTable>();

    [InverseProperty("Status")]
    public virtual ICollection<ResultsTable> ResultsTable { get; set; } = new List<ResultsTable>();

    [InverseProperty("Status")]
    public virtual ICollection<SettingsTable> SettingsTable { get; set; } = new List<SettingsTable>();

    [InverseProperty("Status")]
    public virtual ICollection<SportsSettingsTable> SportsSettingsTable { get; set; } = new List<SportsSettingsTable>();

    [InverseProperty("Status")]
    public virtual ICollection<StateTable> StateTable { get; set; } = new List<StateTable>();

    [InverseProperty("StatusNavigation")]
    public virtual ICollection<UserGroupTable> UserGroupTable { get; set; } = new List<UserGroupTable>();

/*
	#region Constructors

    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
    public StatusTable()
    {

    }

	/// <summary>
    /// Default constructor for StatusTable
    /// </summary>
    /// <param name="db"></param>
	public StatusTable(SportsAppV2Context _db)
	{
		this.StatusID = (byte) StatusValue.Active;
		
		InitializeProperties();

		_db.Add(this);
	}

	#endregion Constructors
*/

    #region Instance methods

	public override string GetPrimaryKeyFieldName()
	{
		return "StatusID";
	}

	public override object GetPrimaryKeyValue()
	{
		return StatusID;
	}

	internal override void BeforeSave(SportsAppV2Context db)
    {
		if(!string.IsNullOrEmpty(this.Status)) this.Status = this.Status.Trim();

		OnBeforeSave(db);

        base.BeforeSave(db);
    }

	public void Delete()
	{
		this.StatusID = (int) StatusValue.Deleted;
		OnDelete();
	}

	#endregion Instance methods

    #region Static Methods

    public static StatusTable GetItem(SportsAppV2Context _db, int id)
    {
        return (from b in _db.StatusTable
                where b.StatusID == id
                select b).FirstOrDefault();
    }

    public static IQueryable<StatusTable> GetAllItems(SportsAppV2Context _db , bool includeInactiveItems = false )
    {
        if(includeInactiveItems)
        {
            return (from b in _db.StatusTable
                    where b.StatusID != (int) StatusValue.Deleted 
                    orderby b.StatusID descending
                    select b);
        }
        else
        {
            return (from b in _db.StatusTable
                    where b.StatusID != (int) StatusValue.Deleted 
                           && b.StatusID != (int) StatusValue.Inactive
                    orderby b.StatusID descending
                    select b);
        }
    }

    public static IQueryable<StatusTable> GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = false)
    {
        return StatusTable.GetAllItems(_db, includeInactiveItems);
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
        return (from b in _db.StatusTable select b);
    }

    #region Interface Methods

    IQueryable<BaseEntityObject> IACSDBObject.GetAllItems(SportsAppV2Context _db, bool includeInactiveItems = true)
    {
        return StatusTable.GetAllItems(_db, includeInactiveItems);
    }

    IQueryable<BaseEntityObject> IACSDBObject.GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = true)
    {
        return StatusTable.GetAllUserItems(_db, userID, includeInactiveItems);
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
