using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.Extension;
using Microsoft.EntityFrameworkCore;

namespace ACS.Sports.DAL.DBModel;

public partial class MenuTable : BaseEntityObject, IACSDBObject
{
    [Key]
    public int MenuID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string MenuName { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? Shortcut { get; set; }

    public short? ModuleID { get; set; }

    public short? ParentID { get; set; }

    public short? CategoryID { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? ShowinToolbox { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Category { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Image { get; set; }

    [DisplayName("Status")]
    public int StatusID { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime CreatedDateTime { get; set; }

    public int? LastModifiedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? LastModifiedDateTime { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("MenuTableCreatedByNavigation")]
    public virtual User_LoginUserTable? CreatedByNavigation { get; set; } = null!;

    [ForeignKey("LastModifiedBy")]
    [InverseProperty("MenuTableLastModifiedByNavigation")]
    public virtual User_LoginUserTable? LastModifiedByNavigation { get; set; }

    [ForeignKey("StatusID")]
    [InverseProperty("MenuTable")]
    public virtual StatusTable? Status { get; set; } = null!;

/*
	#region Constructors

    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
    public MenuTable()
    {

    }

	/// <summary>
    /// Default constructor for MenuTable
    /// </summary>
    /// <param name="db"></param>
	public MenuTable(SportsAppV2Context _db)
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
		return "MenuID";
	}

	public override object GetPrimaryKeyValue()
	{
		return MenuID;
	}

	internal override void BeforeSave(SportsAppV2Context db)
    {
		if(!string.IsNullOrEmpty(this.MenuName)) this.MenuName = this.MenuName.Trim();
		if(!string.IsNullOrEmpty(this.Shortcut)) this.Shortcut = this.Shortcut.Trim();
		if(!string.IsNullOrEmpty(this.ShowinToolbox)) this.ShowinToolbox = this.ShowinToolbox.Trim();
		if(!string.IsNullOrEmpty(this.Category)) this.Category = this.Category.Trim();
		if(!string.IsNullOrEmpty(this.Image)) this.Image = this.Image.Trim();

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

    public static MenuTable GetItem(SportsAppV2Context _db, int id)
    {
        return (from b in _db.MenuTable
                where b.MenuID == id
                select b).FirstOrDefault();
    }

    public static IQueryable<MenuTable> GetAllItems(SportsAppV2Context _db , bool includeInactiveItems = false )
    {
        if(includeInactiveItems)
        {
            return (from b in _db.MenuTable
                    where b.StatusID != (int) StatusValue.Deleted 
                    orderby b.MenuID descending
                    select b);
        }
        else
        {
            return (from b in _db.MenuTable
                    where b.StatusID != (int) StatusValue.Deleted 
                           && b.StatusID != (int) StatusValue.Inactive
                    orderby b.MenuID descending
                    select b);
        }
    }

    public static IQueryable<MenuTable> GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = false)
    {
        return MenuTable.GetAllItems(_db, includeInactiveItems);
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
        return (from b in _db.MenuTable select b);
    }

    #region Interface Methods

    IQueryable<BaseEntityObject> IACSDBObject.GetAllItems(SportsAppV2Context _db, bool includeInactiveItems = true)
    {
        return MenuTable.GetAllItems(_db, includeInactiveItems);
    }

    IQueryable<BaseEntityObject> IACSDBObject.GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = true)
    {
        return MenuTable.GetAllUserItems(_db, userID, includeInactiveItems);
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
