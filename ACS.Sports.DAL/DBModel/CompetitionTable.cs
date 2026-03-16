using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.Extension;
using Microsoft.EntityFrameworkCore;

namespace ACS.Sports.DAL.DBModel;

public partial class CompetitionTable : BaseEntityObject, IACSDBObject
{
    [Key]
    public short CompetitionID { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string CompetitionCode { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string CompetitionName { get; set; } = null!;

    [Column(TypeName = "smalldatetime")]
    public DateTime? StartDate { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? EndDate { get; set; }

    public byte? CompetitionTypeID { get; set; }

    [DisplayName("Status")]
    public int StatusID { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime CreatedDateTime { get; set; }

    public int? LastModifiedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? LastModifiedDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? EventOrganizer { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? EventName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Venue { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? EventDate { get; set; }

    [ForeignKey("CompetitionTypeID")]
    [InverseProperty("CompetitionTable")]
    public virtual CompetitionTypeTable? CompetitionType { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("CompetitionTableCreatedByNavigation")]
    public virtual User_LoginUserTable? CreatedByNavigation { get; set; } = null!;

    [ForeignKey("LastModifiedBy")]
    [InverseProperty("CompetitionTableLastModifiedByNavigation")]
    public virtual User_LoginUserTable? LastModifiedByNavigation { get; set; }

    [InverseProperty("Competition")]
    public virtual ICollection<ParticipantGroupTable> ParticipantGroupTable { get; set; } = new List<ParticipantGroupTable>();

    [InverseProperty("Competition")]
    public virtual ICollection<ParticipantTable> ParticipantTable { get; set; } = new List<ParticipantTable>();

    [InverseProperty("Compatition")]
    public virtual ICollection<ResultsTable> ResultsTable { get; set; } = new List<ResultsTable>();

    [ForeignKey("StatusID")]
    [InverseProperty("CompetitionTable")]
    public virtual StatusTable? Status { get; set; } = null!;

/*
	#region Constructors

    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
    public CompetitionTable()
    {

    }

	/// <summary>
    /// Default constructor for CompetitionTable
    /// </summary>
    /// <param name="db"></param>
	public CompetitionTable(SportsAppV2Context _db)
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
		return "CompetitionID";
	}

	public override object GetPrimaryKeyValue()
	{
		return CompetitionID;
	}

	internal override void BeforeSave(SportsAppV2Context db)
    {
		if(!string.IsNullOrEmpty(this.CompetitionCode)) this.CompetitionCode = this.CompetitionCode.Trim();
		if(!string.IsNullOrEmpty(this.CompetitionName)) this.CompetitionName = this.CompetitionName.Trim();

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

    public static CompetitionTable GetItem(SportsAppV2Context _db, short id)
    {
        return (from b in _db.CompetitionTable
                where b.CompetitionID == id
                select b).FirstOrDefault();
    }

    public static IQueryable<CompetitionTable> GetAllItems(SportsAppV2Context _db , bool includeInactiveItems = false )
    {
        if(includeInactiveItems)
        {
            return (from b in _db.CompetitionTable
                    where b.StatusID != (int) StatusValue.Deleted 
                    orderby b.CompetitionID descending
                    select b);
        }
        else
        {
            return (from b in _db.CompetitionTable
                    where b.StatusID != (int) StatusValue.Deleted 
                           && b.StatusID != (int) StatusValue.Inactive
                    orderby b.CompetitionID descending
                    select b);
        }
    }

    public static IQueryable<CompetitionTable> GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = false)
    {
        return CompetitionTable.GetAllItems(_db, includeInactiveItems);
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
        return (from b in _db.CompetitionTable select b);
    }

    #region Interface Methods

    IQueryable<BaseEntityObject> IACSDBObject.GetAllItems(SportsAppV2Context _db, bool includeInactiveItems = true)
    {
        return CompetitionTable.GetAllItems(_db, includeInactiveItems);
    }

    IQueryable<BaseEntityObject> IACSDBObject.GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = true)
    {
        return CompetitionTable.GetAllUserItems(_db, userID, includeInactiveItems);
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
