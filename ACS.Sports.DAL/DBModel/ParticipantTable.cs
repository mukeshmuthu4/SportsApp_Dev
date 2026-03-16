using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.Extension;
using Microsoft.EntityFrameworkCore;

namespace ACS.Sports.DAL.DBModel;

public partial class ParticipantTable : BaseEntityObject, IACSDBObject
{
    [Key]
    public int ParticipantID { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ParticipantCode { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string? ParticipantName { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string? FatherName { get; set; }

    public short? GroupID { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? DOB { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Gender { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? MobileNo { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Address1 { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Address2 { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Area { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Country { get; set; }

    public short? CompetitionID { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime CreatedDate { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? School { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? StandardName { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? AdmissionNo { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? PhotoNo { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? UIDNo { get; set; }

    [DisplayName("Status")]
    public int StatusID { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime CreatedDateTime { get; set; }

    public int? LastModifiedBy { get; set; }

    [Column(TypeName = "smalldatetime")]
    public DateTime? LastModifiedDateTime { get; set; }

    public int? CityID { get; set; }

    public int? StateID { get; set; }

    [ForeignKey("CityID")]
    [InverseProperty("ParticipantTable")]
    public virtual CityTable? City { get; set; }

    [ForeignKey("CompetitionID")]
    [InverseProperty("ParticipantTable")]
    public virtual CompetitionTable? Competition { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("ParticipantTableCreatedByNavigation")]
    public virtual User_LoginUserTable? CreatedByNavigation { get; set; } = null!;

    [ForeignKey("LastModifiedBy")]
    [InverseProperty("ParticipantTableLastModifiedByNavigation")]
    public virtual User_LoginUserTable? LastModifiedByNavigation { get; set; }

    [InverseProperty("Participant")]
    public virtual ICollection<ParticipantGamesLineItemTable> ParticipantGamesLineItemTable { get; set; } = new List<ParticipantGamesLineItemTable>();

    [InverseProperty("Participant")]
    public virtual ICollection<ResultsTable> ResultsTable { get; set; } = new List<ResultsTable>();

    [ForeignKey("StateID")]
    [InverseProperty("ParticipantTable")]
    public virtual StateTable? State { get; set; }

    [ForeignKey("StatusID")]
    [InverseProperty("ParticipantTable")]
    public virtual StatusTable? Status { get; set; } = null!;

    public int? ZoneID { get; set; }
    public int? SchoolID { get; set; }
    public int? EmisNo { get; set; }
    public string? Class { get; set; }
    /*
        #region Constructors

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ParticipantTable()
        {

        }

        /// <summary>
        /// Default constructor for ParticipantTable
        /// </summary>
        /// <param name="db"></param>
        public ParticipantTable(SportsAppV2Context _db)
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
		return "ParticipantID";
	}

	public override object GetPrimaryKeyValue()
	{
		return ParticipantID;
	}

	internal override void BeforeSave(SportsAppV2Context db)
    {
		if(!string.IsNullOrEmpty(this.ParticipantCode)) this.ParticipantCode = this.ParticipantCode.Trim();
		if(!string.IsNullOrEmpty(this.ParticipantName)) this.ParticipantName = this.ParticipantName.Trim();
		if(!string.IsNullOrEmpty(this.FatherName)) this.FatherName = this.FatherName.Trim();
		if(!string.IsNullOrEmpty(this.Gender)) this.Gender = this.Gender.Trim();
		if(!string.IsNullOrEmpty(this.MobileNo)) this.MobileNo = this.MobileNo.Trim();
		if(!string.IsNullOrEmpty(this.Address1)) this.Address1 = this.Address1.Trim();
		if(!string.IsNullOrEmpty(this.Address2)) this.Address2 = this.Address2.Trim();
		if(!string.IsNullOrEmpty(this.Area)) this.Area = this.Area.Trim();
		if(!string.IsNullOrEmpty(this.Country)) this.Country = this.Country.Trim();
		if(!string.IsNullOrEmpty(this.School)) this.School = this.School.Trim();
		if(!string.IsNullOrEmpty(this.StandardName)) this.StandardName = this.StandardName.Trim();
		if(!string.IsNullOrEmpty(this.AdmissionNo)) this.AdmissionNo = this.AdmissionNo.Trim();
		if(!string.IsNullOrEmpty(this.PhotoNo)) this.PhotoNo = this.PhotoNo.Trim();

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

    public static ParticipantTable GetItem(SportsAppV2Context _db, int id)
    {
        return (from b in _db.ParticipantTable
                where b.ParticipantID == id
                select b).FirstOrDefault();
    }

    public static IQueryable<ParticipantTable> GetAllItems(SportsAppV2Context _db , bool includeInactiveItems = false )
    {
        if(includeInactiveItems)
        {
            return (from b in _db.ParticipantTable
                    where b.StatusID != (int) StatusValue.Deleted 
                    orderby b.ParticipantID descending
                    select b);
        }
        else
        {
            return (from b in _db.ParticipantTable
                    where b.StatusID != (int) StatusValue.Deleted 
                           && b.StatusID != (int) StatusValue.Inactive
                    orderby b.ParticipantID descending
                    select b);
        }
    }

    public static IQueryable<ParticipantTable> GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = false)
    {
        return ParticipantTable.GetAllItems(_db, includeInactiveItems);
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
        return (from b in _db.ParticipantTable select b);
    }

    #region Interface Methods

    IQueryable<BaseEntityObject> IACSDBObject.GetAllItems(SportsAppV2Context _db, bool includeInactiveItems = true)
    {
        return ParticipantTable.GetAllItems(_db, includeInactiveItems);
    }

    IQueryable<BaseEntityObject> IACSDBObject.GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = true)
    {
        return ParticipantTable.GetAllUserItems(_db, userID, includeInactiveItems);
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
