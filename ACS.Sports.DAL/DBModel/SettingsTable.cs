using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.Extension;
using Microsoft.EntityFrameworkCore;

namespace ACS.Sports.DAL.DBModel;

public partial class SettingsTable : BaseEntityObject, IACSDBObject
{
    [Key]
    public int SettingsID { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? SettingsCode { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Prefix { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Suffix { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? NumberFormat { get; set; }

    public short? LastUsedNo { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? TableName { get; set; }

    [DisplayName("Status")]
    public int StatusID { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime CreatedDateTime { get; set; }

    public int? LastModifiedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? LastModifiedDateTime { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("SettingsTableCreatedByNavigation")]
    public virtual User_LoginUserTable? CreatedByNavigation { get; set; } = null!;

    [ForeignKey("LastModifiedBy")]
    [InverseProperty("SettingsTableLastModifiedByNavigation")]
    public virtual User_LoginUserTable? LastModifiedByNavigation { get; set; }

    [ForeignKey("StatusID")]
    [InverseProperty("SettingsTable")]
    public virtual StatusTable? Status { get; set; } = null!;

/*
	#region Constructors

    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
    public SettingsTable()
    {

    }

	/// <summary>
    /// Default constructor for SettingsTable
    /// </summary>
    /// <param name="db"></param>
	public SettingsTable(SportsAppV2Context _db)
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
		return "SettingsID";
	}

	public override object GetPrimaryKeyValue()
	{
		return SettingsID;
	}

	internal override void BeforeSave(SportsAppV2Context db)
    {
		if(!string.IsNullOrEmpty(this.SettingsCode)) this.SettingsCode = this.SettingsCode.Trim();
		if(!string.IsNullOrEmpty(this.Prefix)) this.Prefix = this.Prefix.Trim();
		if(!string.IsNullOrEmpty(this.Suffix)) this.Suffix = this.Suffix.Trim();
		if(!string.IsNullOrEmpty(this.NumberFormat)) this.NumberFormat = this.NumberFormat.Trim();
		if(!string.IsNullOrEmpty(this.TableName)) this.TableName = this.TableName.Trim();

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

    public static SettingsTable GetItem(SportsAppV2Context _db, int id)
    {
        return (from b in _db.SettingsTable
                where b.SettingsID == id
                select b).FirstOrDefault();
    }

    public static IQueryable<SettingsTable> GetAllItems(SportsAppV2Context _db , bool includeInactiveItems = false )
    {
        if(includeInactiveItems)
        {
            return (from b in _db.SettingsTable
                    where b.StatusID != (int) StatusValue.Deleted 
                    orderby b.SettingsID descending
                    select b);
        }
        else
        {
            return (from b in _db.SettingsTable
                    where b.StatusID != (int) StatusValue.Deleted 
                           && b.StatusID != (int) StatusValue.Inactive
                    orderby b.SettingsID descending
                    select b);
        }
    }

    public static IQueryable<SettingsTable> GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = false)
    {
        return SettingsTable.GetAllItems(_db, includeInactiveItems);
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
        return (from b in _db.SettingsTable select b);
    }

    #region Interface Methods

    IQueryable<BaseEntityObject> IACSDBObject.GetAllItems(SportsAppV2Context _db, bool includeInactiveItems = true)
    {
        return SettingsTable.GetAllItems(_db, includeInactiveItems);
    }

    IQueryable<BaseEntityObject> IACSDBObject.GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = true)
    {
        return SettingsTable.GetAllUserItems(_db, userID, includeInactiveItems);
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
