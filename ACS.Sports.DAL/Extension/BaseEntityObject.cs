using System;
using System.Collections.Generic;
using System.Text;
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.DBContext;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Castle.Components.DictionaryAdapter.Xml;
using System.ComponentModel.DataAnnotations;

namespace ACS.Sports.DAL.Extension
{
    public class BaseEntityObject
    {
        private Dictionary<string, AuditLogPropertyValue> changeAudit = new Dictionary<string, AuditLogPropertyValue>();

        [NotMapped]
        public int CurrentPageID { get; set; }

        [NotMapped]
        public static int CurrentUserLanguageID { get; set; }
        public static object UserGridColumnTable { get; private set; }

        public static List<string> auditLogNotRequiredProperies = new List<string>()
        {
            "Createddatetime",
            "Createdby",
            "Lastmodifyby",
            "Lastmodifieddate",
            "Lastmodifieddatetime"
        };

        public static List<string> auditLogNotRequiredTables = new List<string>()
            {
                "APPLICATIONERRORLOGTABLE"
            };

        public BaseEntityObject()
        {
            CurrentUserLanguageID = 1;
        }

        public static IQueryable<object> ConvertToGridData<T>(IEnumerable<T> data, string columnIndexName = "", string primaryKeyField = "")
        {
            string entityName = typeof(T).Name;
            if (string.IsNullOrEmpty(columnIndexName) || string.IsNullOrEmpty(primaryKeyField))
            {
                BaseEntityObject obj = Activator.CreateInstance<T>() as BaseEntityObject;
                if (obj == null)
                    return data.AsQueryable() as IQueryable<object>;

                if (string.IsNullOrEmpty(columnIndexName))
                {
                    columnIndexName = entityName.Replace("Table", "");
                }
                if (string.IsNullOrEmpty(primaryKeyField))
                {
                    primaryKeyField = obj.GetPrimaryKeyFieldName();
                }
            }

            //var columnNames = UserGridColumnTable.GetUserColumns(columnIndexName).Where(b => b.MasterGridLineItem.FieldName != primaryKeyField);
            //if (!string.IsNullOrEmpty(primaryKeyField))
            //    columnNames = columnNames.Where(b => b.MasterGridLineItem.FieldName.ToUpper() != primaryKeyField.ToUpper());

            //var columnList = "new (" + primaryKeyField;
            //foreach (var itm in columnNames)
            //{
            //    columnList += ", " + itm.MasterGridLineItem.FieldName + " as " + itm.MasterGridLineItem.FieldName.Replace('.', '_');
            //}

            ////Remove the last , and add )
            //columnList = columnList + ")";

            var newQry = data.AsQueryable() as IQueryable<object>;
            return newQry;
        }

        public virtual string GetPrimaryKeyFieldName()
        {
            return GetType().Name.Replace("Table", "ID");
        }

        public virtual object GetPrimaryKeyValue()
        {
            return GetFieldValue(GetPrimaryKeyFieldName());
        }

        protected virtual IQueryable GetAllItemsQuery(SportsAppV2Context db)
        {
            return ((IACSDBObject)this).GetAllItems(db);
        }

        internal virtual void BeforeSave(SportsAppV2Context db)
        {

        }

        internal virtual bool ValidateObject(ValidateEventArgs<SportsAppV2Context> args)
        {
            return true;
        }

        public virtual bool ValidateUniqueKey(SportsAppV2Context db)
        {
            var qry = GetAllItemsQuery(db);
            var type = GetType();

            //Get All unique fields
            //var entry = db.Entry(type);

            if (Attribute.IsDefined(type, typeof(IndexAttribute)))
            {
                var itms = Attribute.GetCustomAttributes(type, typeof(IndexAttribute));
                foreach (IndexAttribute itm in itms)
                {
                    if (itm.IsUnique)
                    {
                        var val = GetFieldValue(itm.PropertyNames[0]);
                        var nQry = qry.Where($"{itm.PropertyNames[0]} == @0 AND {GetPrimaryKeyFieldName()} <> @1", val, GetPrimaryKeyValue());

                        if (nQry.Any())
                        {
                            throw new ValidationException($"{itm.PropertyNames[0]} '{val}' already exists");
                        }
                    }
                }
            }

            return true;
        }

        public virtual void UpdateUniqueKey(SportsAppV2Context db)
        {
            var type = GetType();

            //Get All unique fields
            //var entry = db.Entry(type);

            if (Attribute.IsDefined(type, typeof(IndexAttribute)))
            {
                var itms = Attribute.GetCustomAttributes(type, typeof(IndexAttribute));
                foreach (IndexAttribute itm in itms)
                {
                    if (itm.IsUnique)
                    {
                        PropertyDescriptorCollection propCollection = TypeDescriptor.GetProperties(GetType());
                        PropertyDescriptor prop = propCollection[itm.PropertyNames[0]];

                        if (prop.PropertyType == typeof(string))
                        {
                            var val = GetFieldValue(itm.PropertyNames[0]);

                            SetFieldValue(itm.PropertyNames[0], val + "_" + GetPrimaryKeyValue());
                        }
                    }
                }
            }
        }

        public object GetFieldValue(string fieldName)
        {
            PropertyDescriptorCollection propCollection = TypeDescriptor.GetProperties(GetType());
            PropertyDescriptor prop = propCollection[fieldName];

            if (prop != null)
            {
                return prop.GetValue(this);
            }

            return null;
        }

        public void SetFieldValue(string fieldName, object value)
        {
            PropertyDescriptorCollection propCollection = TypeDescriptor.GetProperties(GetType());
            PropertyDescriptor prop = propCollection[fieldName];

            if (prop != null)
            {
                prop.SetValue(this, value);
            }
        }

        internal virtual void AuditChange(string propertyName, object oldValue, object newValue, string primaryKeyID)
        {
            if (oldValue == newValue) return;
            if (oldValue != null && newValue != null && oldValue.Equals(newValue)) return;

            if (changeAudit.ContainsKey(propertyName))
            {
                if (changeAudit[propertyName].OldValue == newValue)
                    changeAudit.Remove(propertyName);
                else
                    changeAudit[propertyName].NewValue = newValue;
            }
            else
                changeAudit.Add(propertyName, new AuditLogPropertyValue(oldValue, newValue, primaryKeyID));
        }

        //public string GetPrimaryKeyValue(AMSContext db, BaseEntityObject tableName)
        //{
        //    IEnumerable<string> primaryKeys = GetKeyPropertyNames(db, tableName.GetType());
        //    int i = 1;
        //    foreach (var keys in primaryKeys)
        //    {
        //        if (i == 1)
        //        {
        //            i = i + 1;
        //            return keys;
        //        }
        //    }
        //    return string.Empty;
        //}
        //protected static IEnumerable<string> GetKeyPropertyNames(AMSContext db, Type type)
        //{
        //    var objectContext = ((IObjectContextAdapter)db).ObjectContext;

        //    return GetKeyPropertyNames(type, objectContext.MetadataWorkspace);
        //}

        //private static IEnumerable<string> GetKeyPropertyNames(Type type, MetadataWorkspace workspace)
        //{
        //    EdmType edmType;

        //    if (workspace.TryGetType(type.Name, type.Namespace, DataSpace.OSpace, out edmType))
        //    {
        //        return edmType.MetadataProperties.Where(mp => mp.Name == "KeyMembers")
        //            .SelectMany(mp => mp.Value as ReadOnlyMetadataCollection<EdmMember>)
        //            .OfType<EdmProperty>().Select(edmProperty => edmProperty.Name);
        //    }

        //    return null;
        //}
        //protected virtual EntityKeyMember[] GetPrimaryKeys(AMSContext db, EntityEntry<BaseEntityObject> trand)
        //{
        //    var objectStateEntry = ((IObjectContextAdapter)db).ObjectContext.ObjectStateManager.GetObjectStateEntry(trand.Entity);
        //    return objectStateEntry.EntityKey.EntityKeyValues;



        //    return null;
        //}

        //internal virtual void CreateAuditLogs(SportsAppV2Context db, int actionType, AuditLogTransactionTable trans, EntityEntry<BaseEntityObject> transData)
        //{
        ////get the metadata of the class
        ////if (!AuditLogRequiredAttribute.IsAuditLogRequiredForClass(this.GetType()))
        ////    return;
        //// IEnumerable<string> primaryKeys = GetKeyPropertyNames(db, this.GetType());

        //AuditLogTable logTable = new AuditLogTable();
        //logTable.ActionType = actionType;
        //int i = 1;
        ////foreach (var keys in primaryKeys)
        ////{
        ////    if (i == 1)
        ////    {
        ////        i = i + 1;
        ////        var val = GetFieldValue(keys);
        ////        if (val != null)
        ////            logTable.Auditedobjectkeyvalue1 = val + "";
        ////        else
        //logTable.AuditedObjectKeyValue1 = null;
        ////}

        //logTable.AuditedObjectKeyValue2 = null;
        ////    if (1 == 2)
        ////    {
        ////        var val = GetFieldValue(keys);
        ////        i = i + 1;
        ////        if (val != null)
        ////            logTable.Auditedobjectkeyvalue2 = val + "";
        ////    }

        ////}

        //if (this.GetType() != null)
        //    logTable.EntityName = this.GetType().Name;
        //else
        //    logTable.EntityName = this.GetType().Name;

        //logTable.AuditLogTransaction = trans;

        //if ((actionType == 1) || (actionType == 3))
        //{
        //    trans.AuditLogTable.Add(logTable);
        //    logTable.AuditLogTransaction = trans;

        //    return;
        //}

        //bool foundLineItems = false;
        //foreach (var property in changeAudit.Keys)
        //{
        //    if (auditLogNotRequiredProperies.Contains(property))
        //        continue;

        //    //if (!AuditLogRequiredAttribute.IsAuditLogRequiredForProperty(this.GetType(), property))
        //    //    continue;

        //    AuditLogLineItemTable lineItem = new AuditLogLineItemTable();
        //    string str = property;
        //    string realStr = "";
        //    bool previousIsCapital = false;
        //    foreach (char c in str)
        //    {
        //        if ((char.IsUpper(c)) && (!previousIsCapital))
        //        {
        //            realStr += " ";
        //        }

        //        previousIsCapital = char.IsUpper(c);

        //        realStr += c;
        //    }
        //    str = realStr.Trim();

        //    lineItem.FieldName = str;
        //    lineItem.NewValue = changeAudit[property].NewValue + "";
        //    lineItem.OldValue = changeAudit[property].OldValue + "";
        //    lineItem.AuditLog = logTable;
        //    db.AuditLogLineItemTable.Add(lineItem);
        //    foundLineItems = true;
        //}

        //if (foundLineItems)
        //{
        //    trans.AuditLogTable.Add(logTable);
        //    logTable.AuditLogTransaction = trans;
        //    db.AuditLogTable.Add(logTable);

        //}

        //}

        //public virtual BaseEntityObject GetItem(AMSContext _db, int? id)
        //{
        //    return null;
        //}

        //public virtual BaseEntityObject GetItem(AMSContext _db, int id)
        //{
        //    return null;
        //}

        //public virtual IQueryable<BaseEntityObject> GetAllItems(AMSContext _db, bool includeInactiveItems = true)
        //{
        //    return null;
        //}
    }
}
