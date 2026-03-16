using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.Extension;
using Microsoft.EntityFrameworkCore;

namespace ACS.Sports.DAL.DBModel;

public partial class CategoryTable : BaseEntityObject, IACSDBObject
{
    [Key]
    public int CategoryID { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? Description { get; set; }

    [DisplayName("Status")]
    public int StatusID { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime CreatedDateTime { get; set; }

    public int? LastModifiedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? LastModifiedDateTime { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("CategoryTableCreatedByNavigation")]
    public virtual User_LoginUserTable? CreatedByNavigation { get; set; } = null!;

    [ForeignKey("LastModifiedBy")]
    [InverseProperty("CategoryTableLastModifiedByNavigation")]
    public virtual User_LoginUserTable? LastModifiedByNavigation { get; set; }

    [ForeignKey("StatusID")]
    [InverseProperty("CategoryTable")]
    public virtual StatusTable? Status { get; set; } = null!;

/*
	#region Constructors

    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
    public CategoryTable()
    {

    }

	/// <summary>
    /// Default constructor for CategoryTable
    /// </summary>
    /// <param name="db"></param>
	public CategoryTable(SportsAppV2Context _db)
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
		return "CategoryID";
	}

	public override object GetPrimaryKeyValue()
	{
		return CategoryID;
	}

	internal override void BeforeSave(SportsAppV2Context db)
    {
		if(!string.IsNullOrEmpty(this.Description)) this.Description = this.Description.Trim();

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

    public static CategoryTable GetItem(SportsAppV2Context _db, int id)
    {
        return (from b in _db.CategoryTable
                where b.CategoryID == id
                select b).FirstOrDefault();
    }

    public static IQueryable<CategoryTable> GetAllItems(SportsAppV2Context _db , bool includeInactiveItems = false )
    {
        if(includeInactiveItems)
        {
            return (from b in _db.CategoryTable
                    where b.StatusID != (int) StatusValue.Deleted 
                    orderby b.CategoryID descending
                    select b);
        }
        else
        {
            return (from b in _db.CategoryTable
                    where b.StatusID != (int) StatusValue.Deleted 
                           && b.StatusID != (int) StatusValue.Inactive
                    orderby b.CategoryID descending
                    select b);
        }
    }

    public static IQueryable<CategoryTable> GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = false)
    {
        return CategoryTable.GetAllItems(_db, includeInactiveItems);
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
        return (from b in _db.CategoryTable select b);
    }

    #region Interface Methods

    IQueryable<BaseEntityObject> IACSDBObject.GetAllItems(SportsAppV2Context _db, bool includeInactiveItems = true)
    {
        return CategoryTable.GetAllItems(_db, includeInactiveItems);
    }

    IQueryable<BaseEntityObject> IACSDBObject.GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = true)
    {
        return CategoryTable.GetAllUserItems(_db, userID, includeInactiveItems);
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
