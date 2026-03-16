using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.Extension;
using Microsoft.EntityFrameworkCore;

namespace ACS.Sports.DAL.DBModel;

public partial class GameTable : BaseEntityObject, IACSDBObject
{
    [Key]
    public short GameID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string GameCode { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string GameName { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string ResultType { get; set; } = null!;

    //[StringLength(50)]
    //[Unicode(false)]
    //public string HeatsType { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? GameResultCardType { get; set; }

    public bool IsRelay { get; set; }

    [Required]
    public bool? IsManualPosition { get; set; }

    [DisplayName("Status")]
    public int StatusID { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime CreatedDateTime { get; set; }

    public int? LastModifiedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? LastModifiedDateTime { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("GameTableCreatedByNavigation")]
    public virtual User_LoginUserTable? CreatedByNavigation { get; set; } = null!;

    [ForeignKey("LastModifiedBy")]
    [InverseProperty("GameTableLastModifiedByNavigation")]
    public virtual User_LoginUserTable? LastModifiedByNavigation { get; set; }

    [InverseProperty("Game")]
    public virtual ICollection<ParticipantGamesLineItemTable> ParticipantGamesLineItemTable { get; set; } = new List<ParticipantGamesLineItemTable>();

    [InverseProperty("Game")]
    public virtual ICollection<ParticipantGroupTable> ParticipantGroupTable { get; set; } = new List<ParticipantGroupTable>();

    [InverseProperty("Game")]
    public virtual ICollection<ResultsTable> ResultsTable { get; set; } = new List<ResultsTable>();

    [ForeignKey("StatusID")]
    [InverseProperty("GameTable")]
    public virtual StatusTable? Status { get; set; } = null!;

/*
	#region Constructors

    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
    public GameTable()
    {

    }

	/// <summary>
    /// Default constructor for GameTable
    /// </summary>
    /// <param name="db"></param>
	public GameTable(SportsAppV2Context _db)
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
		return "GameID";
	}

	public override object GetPrimaryKeyValue()
	{
		return GameID;
	}

	internal override void BeforeSave(SportsAppV2Context db)
    {
		if(!string.IsNullOrEmpty(this.GameCode)) this.GameCode = this.GameCode.Trim();
		if(!string.IsNullOrEmpty(this.GameName)) this.GameName = this.GameName.Trim();
		if(!string.IsNullOrEmpty(this.ResultType)) this.ResultType = this.ResultType.Trim();
		if(!string.IsNullOrEmpty(this.GameResultCardType)) this.GameResultCardType = this.GameResultCardType.Trim();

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

    public static GameTable GetItem(SportsAppV2Context _db, short id)
    {
        return (from b in _db.GameTable
                where b.GameID == id
                select b).FirstOrDefault();
    }

    public static IQueryable<GameTable> GetAllItems(SportsAppV2Context _db , bool includeInactiveItems = false )
    {
        if(includeInactiveItems)
        {
            return (from b in _db.GameTable
                    where b.StatusID != (int) StatusValue.Deleted 
                    orderby b.GameID descending
                    select b);
        }
        else
        {
            return (from b in _db.GameTable
                    where b.StatusID != (int) StatusValue.Deleted 
                           && b.StatusID != (int) StatusValue.Inactive
                    orderby b.GameID descending
                    select b);
        }
    }

    public static IQueryable<GameTable> GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = false)
    {
        return GameTable.GetAllItems(_db, includeInactiveItems);
    }

    public static bool DeleteItem(SportsAppV2Context _db, short id)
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
        return (from b in _db.GameTable select b);
    }

    #region Interface Methods

    IQueryable<BaseEntityObject> IACSDBObject.GetAllItems(SportsAppV2Context _db, bool includeInactiveItems = true)
    {
        return GameTable.GetAllItems(_db, includeInactiveItems);
    }

    IQueryable<BaseEntityObject> IACSDBObject.GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = true)
    {
        return GameTable.GetAllUserItems(_db, userID, includeInactiveItems);
    }

    BaseEntityObject IACSDBObject.GetItemByID(SportsAppV2Context _db, long itemID)
    {
        return GetItem(_db, (short) itemID);
    }

    bool IACSDBObject.DeleteObject()
    {
        this.Delete();

        return true;
    }

    #endregion Interface Methods
}
