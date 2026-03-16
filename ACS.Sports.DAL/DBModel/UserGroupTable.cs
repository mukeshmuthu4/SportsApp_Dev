using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.Extension;
using Microsoft.EntityFrameworkCore;

namespace ACS.Sports.DAL.DBModel;

public partial class UserGroupTable : BaseEntityObject, IACSDBObject
{
    [Key]
    public int UserGroupID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string UserGroupName { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? Description { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [DisplayName("Status")]
    public int StatusID { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime CreatedDateTime { get; set; }

    public int? LastModifiedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? LastModifiedDateTime { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("UserGroupTableCreatedByNavigation")]
    public virtual User_LoginUserTable? CreatedByNavigation { get; set; } = null!;

    [ForeignKey("LastModifiedBy")]
    [InverseProperty("UserGroupTableLastModifiedByNavigation")]
    public virtual User_LoginUserTable? LastModifiedByNavigation { get; set; }

    [ForeignKey("StatusID")]
    [InverseProperty("UserGroupTable")]
    public virtual StatusTable? StatusNavigation { get; set; } = null!;

/*
	#region Constructors

    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
    public UserGroupTable()
    {

    }

	/// <summary>
    /// Default constructor for UserGroupTable
    /// </summary>
    /// <param name="db"></param>
	public UserGroupTable(SportsAppV2Context _db)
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
		return "UserGroupID";
	}

	public override object GetPrimaryKeyValue()
	{
		return UserGroupID;
	}

	internal override void BeforeSave(SportsAppV2Context db)
    {
		if(!string.IsNullOrEmpty(this.UserGroupName)) this.UserGroupName = this.UserGroupName.Trim();
		if(!string.IsNullOrEmpty(this.Description)) this.Description = this.Description.Trim();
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

    public static UserGroupTable GetItem(SportsAppV2Context _db, int id)
    {
        return (from b in _db.UserGroupTable
                where b.UserGroupID == id
                select b).FirstOrDefault();
    }

    public static IQueryable<UserGroupTable> GetAllItems(SportsAppV2Context _db , bool includeInactiveItems = false )
    {
        if(includeInactiveItems)
        {
            return (from b in _db.UserGroupTable
                    where b.StatusID != (int) StatusValue.Deleted 
                    orderby b.UserGroupID descending
                    select b);
        }
        else
        {
            return (from b in _db.UserGroupTable
                    where b.StatusID != (int) StatusValue.Deleted 
                           && b.StatusID != (int) StatusValue.Inactive
                    orderby b.UserGroupID descending
                    select b);
        }
    }

    public static IQueryable<UserGroupTable> GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = false)
    {
        return UserGroupTable.GetAllItems(_db, includeInactiveItems);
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
        return (from b in _db.UserGroupTable select b);
    }

    #region Interface Methods

    IQueryable<BaseEntityObject> IACSDBObject.GetAllItems(SportsAppV2Context _db, bool includeInactiveItems = true)
    {
        return UserGroupTable.GetAllItems(_db, includeInactiveItems);
    }

    IQueryable<BaseEntityObject> IACSDBObject.GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = true)
    {
        return UserGroupTable.GetAllUserItems(_db, userID, includeInactiveItems);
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
