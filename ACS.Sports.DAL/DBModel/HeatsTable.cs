using ACS.Sports.DAL.Extension;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic; 
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ACS.Sports.DAL.DBContext;

namespace ACS.Sports.DAL.DBModel
{
    public partial class HeatsTable : BaseEntityObject, IACSDBObject
    {
        [Key]
        public int ResultID { get; set; }

        public short? CompatitionID { get; set; }

        public short? GameID { get; set; }

        public short? AgeGroupID { get; set; }

        [StringLength(50)]
        [Unicode(false)]
        public string? Gender { get; set; }

        public int? ParticipantID { get; set; }

        public byte? Position { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? Data { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? Time { get; set; }

        public int? MSecond { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? MR { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? NR { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? EventNo { get; set; }
        public string? Wind { get; set; }

        public string? Performance { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? BipNo { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime EventDate { get; set; }

        [StringLength(50)]
        [Unicode(false)]
        public string? PreviousRecord { get; set; }

        [StringLength(50)]
        [Unicode(false)]
        public string? CertificateNo { get; set; }

        [DisplayName("Status")]
        public int StatusID { get; set; }

        public int CreatedBy { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime CreatedDateTime { get; set; }

        public int? LastModifiedBy { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? LastModifiedDateTime { get; set; }

        [ForeignKey("AgeGroupID")]
        [InverseProperty("ResultsTable")]
        public virtual AgeGroupTable? AgeGroup { get; set; }

        [ForeignKey("CompatitionID")]
        [InverseProperty("ResultsTable")]
        public virtual CompetitionTable? Compatition { get; set; }

        [ForeignKey("CreatedBy")]
        [InverseProperty("ResultsTableCreatedByNavigation")]
        public virtual User_LoginUserTable? CreatedByNavigation { get; set; } = null!;

        [ForeignKey("GameID")]
        [InverseProperty("ResultsTable")]
        public virtual GameTable? Game { get; set; }

        [ForeignKey("LastModifiedBy")]
        [InverseProperty("ResultsTableLastModifiedByNavigation")]
        public virtual User_LoginUserTable? LastModifiedByNavigation { get; set; }

        [ForeignKey("ParticipantID")]
        [InverseProperty("ResultsTable")]
        public virtual ParticipantTable? Participant { get; set; }

        [ForeignKey("StatusID")]
        [InverseProperty("ResultsTable")]
        public virtual StatusTable? Status { get; set; } = null!;

        /*
            #region Constructors

            //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
            public ResultsTable()
            {

            }

            /// <summary>
            /// Default constructor for ResultsTable
            /// </summary>
            /// <param name="db"></param>
            public ResultsTable(SportsAppV2Context _db)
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
            return "ResultID";
        }

        public override object GetPrimaryKeyValue()
        {
            return ResultID;
        }

        internal override void BeforeSave(SportsAppV2Context db)
        {
            if (!string.IsNullOrEmpty(this.Gender)) this.Gender = this.Gender.Trim();
            if (!string.IsNullOrEmpty(this.Data)) this.Data = this.Data.Trim();
            if (!string.IsNullOrEmpty(this.BipNo)) this.BipNo = this.BipNo.Trim();
            if (!string.IsNullOrEmpty(this.PreviousRecord)) this.PreviousRecord = this.PreviousRecord.Trim();
            if (!string.IsNullOrEmpty(this.CertificateNo)) this.CertificateNo = this.CertificateNo.Trim();

            OnBeforeSave(db);

            base.BeforeSave(db);
        }

        public void Delete()
        {
            this.StatusID = (int)StatusValue.Deleted;
            OnDelete();
        }

        #endregion Instance methods

        #region Static Methods

        public static ResultsTable GetItem(SportsAppV2Context _db, int id)
        {
            return (from b in _db.ResultsTable
                    where b.ResultID == id
                    select b).FirstOrDefault();
        }

        public static IQueryable<ResultsTable> GetAllItems(SportsAppV2Context _db, bool includeInactiveItems = false)
        {
            if (includeInactiveItems)
            {
                return (from b in _db.ResultsTable
                        where b.StatusID != (int)StatusValue.Deleted
                        orderby b.ResultID descending
                        select b);
            }
            else
            {
                return (from b in _db.ResultsTable
                        where b.StatusID != (int)StatusValue.Deleted
                               && b.StatusID != (int)StatusValue.Inactive
                        orderby b.ResultID descending
                        select b);
            }
        }

        public static IQueryable<ResultsTable> GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = false)
        {
            return ResultsTable.GetAllItems(_db, includeInactiveItems);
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
            return (from b in _db.ResultsTable select b);
        }

        #region Interface Methods

        IQueryable<BaseEntityObject> IACSDBObject.GetAllItems(SportsAppV2Context _db, bool includeInactiveItems = true)
        {
            return ResultsTable.GetAllItems(_db, includeInactiveItems);
        }

        IQueryable<BaseEntityObject> IACSDBObject.GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = true)
        {
            return ResultsTable.GetAllUserItems(_db, userID, includeInactiveItems);
        }

        BaseEntityObject IACSDBObject.GetItemByID(SportsAppV2Context _db, long itemID)
        {
            return GetItem(_db, (int)itemID);
        }

        bool IACSDBObject.DeleteObject()
        {
            this.Delete();

            return true;
        }

        #endregion Interface Methods
    }
}