using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.Extension;
using Microsoft.EntityFrameworkCore;

namespace ACS.Sports.DAL.DBModel;

public partial class CityTable : BaseEntityObject, IACSDBObject
{
    [Key]
    public int CityID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CityName { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? CityShortName { get; set; }

    [DisplayName("Status")]
    public int StatusID { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime CreatedDateTime { get; set; }

    public int? LastModifiedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? LastModifiedDateTime { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("CityTableCreatedByNavigation")]
    public virtual User_LoginUserTable? CreatedByNavigation { get; set; } = null!;

    [ForeignKey("LastModifiedBy")]
    [InverseProperty("CityTableLastModifiedByNavigation")]
    public virtual User_LoginUserTable? LastModifiedByNavigation { get; set; }

    [InverseProperty("City")]
    public virtual ICollection<ParticipantTable> ParticipantTable { get; set; } = new List<ParticipantTable>();

    [ForeignKey("StatusID")]
    [InverseProperty("CityTable")]
    public virtual StatusTable? Status { get; set; } = null!;

/*
	#region Constructors

    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
    public CityTable()
    {

    }

	/// <summary>
    /// Default constructor for CityTable
    /// </summary>
    /// <param name="db"></param>
	public CityTable(SportsAppV2Context _db)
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
		return "CityID";
	}

	public override object GetPrimaryKeyValue()
	{
		return CityID;
	}

	internal override void BeforeSave(SportsAppV2Context db)
    {
		if(!string.IsNullOrEmpty(this.CityName)) this.CityName = this.CityName.Trim();
		if(!string.IsNullOrEmpty(this.CityShortName)) this.CityShortName = this.CityShortName.Trim();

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

    public static CityTable GetItem(SportsAppV2Context _db, int id)
    {
        return (from b in _db.CityTable
                where b.CityID == id
                select b).FirstOrDefault();
    }

    public static IQueryable<CityTable> GetAllItems(SportsAppV2Context _db , bool includeInactiveItems = false )
    {
        if(includeInactiveItems)
        {
            return (from b in _db.CityTable
                    where b.StatusID != (int) StatusValue.Deleted 
                    orderby b.CityID descending
                    select b);
        }
        else
        {
            return (from b in _db.CityTable
                    where b.StatusID != (int) StatusValue.Deleted 
                           && b.StatusID != (int) StatusValue.Inactive
                    orderby b.CityID descending
                    select b);
        }
    }

    public static IQueryable<CityTable> GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = false)
    {
        return CityTable.GetAllItems(_db, includeInactiveItems);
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
        return (from b in _db.CityTable select b);
    }

    #region Interface Methods

    IQueryable<BaseEntityObject> IACSDBObject.GetAllItems(SportsAppV2Context _db, bool includeInactiveItems = true)
    {
        return CityTable.GetAllItems(_db, includeInactiveItems);
    }

    IQueryable<BaseEntityObject> IACSDBObject.GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = true)
    {
        return CityTable.GetAllUserItems(_db, userID, includeInactiveItems);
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
