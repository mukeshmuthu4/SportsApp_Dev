using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.Extension;
using Microsoft.EntityFrameworkCore;

namespace ACS.Sports.DAL.DBModel;

public partial class ParticipantGroupTable : BaseEntityObject, IACSDBObject
{
    [Key]
    public int ParticipantGroupID { get; set; }

    public short CompetitionID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Gender { get; set; } = null!;

    public short AgeGroupID { get; set; }

    public short GameID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ParticipantGroupNo { get; set; }

    [DisplayName("Status")]
    public int StatusID { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime CreatedDateTime { get; set; }

    public int? LastModifiedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? LastModifiedDateTime { get; set; }

    [ForeignKey("AgeGroupID")]
    [InverseProperty("ParticipantGroupTable")]
    public virtual AgeGroupTable? AgeGroup { get; set; } = null!;

    [ForeignKey("CompetitionID")]
    [InverseProperty("ParticipantGroupTable")]
    public virtual CompetitionTable? Competition { get; set; } = null!;

    [ForeignKey("CreatedBy")]
    [InverseProperty("ParticipantGroupTableCreatedByNavigation")]
    public virtual User_LoginUserTable? CreatedByNavigation { get; set; } = null!;

    [ForeignKey("GameID")]
    [InverseProperty("ParticipantGroupTable")]
    public virtual GameTable? Game { get; set; } = null!;

    [ForeignKey("LastModifiedBy")]
    [InverseProperty("ParticipantGroupTableLastModifiedByNavigation")]
    public virtual User_LoginUserTable? LastModifiedByNavigation { get; set; }

    [ForeignKey("StatusID")]
    [InverseProperty("ParticipantGroupTable")]
    public virtual StatusTable? Status { get; set; } = null!;

/*
	#region Constructors

    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
    public ParticipantGroupTable()
    {

    }

	/// <summary>
    /// Default constructor for ParticipantGroupTable
    /// </summary>
    /// <param name="db"></param>
	public ParticipantGroupTable(SportsAppV2Context _db)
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
		return "ParticipantGroupID";
	}

	public override object GetPrimaryKeyValue()
	{
		return ParticipantGroupID;
	}

	internal override void BeforeSave(SportsAppV2Context db)
    {
		if(!string.IsNullOrEmpty(this.Gender)) this.Gender = this.Gender.Trim();
		if(!string.IsNullOrEmpty(this.ParticipantGroupNo)) this.ParticipantGroupNo = this.ParticipantGroupNo.Trim();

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

    public static ParticipantGroupTable GetItem(SportsAppV2Context _db, int id)
    {
        return (from b in _db.ParticipantGroupTable
                where b.ParticipantGroupID == id
                select b).FirstOrDefault();
    }

    public static IQueryable<ParticipantGroupTable> GetAllItems(SportsAppV2Context _db , bool includeInactiveItems = false )
    {
        if(includeInactiveItems)
        {
            return (from b in _db.ParticipantGroupTable
                    where b.StatusID != (int) StatusValue.Deleted 
                    orderby b.ParticipantGroupID descending
                    select b);
        }
        else
        {
            return (from b in _db.ParticipantGroupTable
                    where b.StatusID != (int) StatusValue.Deleted 
                           && b.StatusID != (int) StatusValue.Inactive
                    orderby b.ParticipantGroupID descending
                    select b);
        }
    }

    public static IQueryable<ParticipantGroupTable> GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = false)
    {
        return ParticipantGroupTable.GetAllItems(_db, includeInactiveItems);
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
        return (from b in _db.ParticipantGroupTable select b);
    }

    #region Interface Methods

    IQueryable<BaseEntityObject> IACSDBObject.GetAllItems(SportsAppV2Context _db, bool includeInactiveItems = true)
    {
        return ParticipantGroupTable.GetAllItems(_db, includeInactiveItems);
    }

    IQueryable<BaseEntityObject> IACSDBObject.GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = true)
    {
        return ParticipantGroupTable.GetAllUserItems(_db, userID, includeInactiveItems);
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
