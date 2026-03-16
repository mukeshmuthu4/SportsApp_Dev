
using System.Data;

namespace ACS.Sports.App.Models
{
    public class ReportDetailModel
    {
        public string ReportName { get; set; }
        public List<ParameterList> ParameterData { get; set; } = new List<ParameterList>();
    }
}

public class ParameterList
{
    public string ParamName { get; set; }
    public string ParamValue { get; set; }

}
public class ReportOrderbyColumns
{
    public string OrderbyColumnValue { get; set; }
    public string OrderbyColumnName { get; set; }
    public string OrderbyType { get; set; }
}
public class QueryParameterCollection : List<QueryParameter>
{
}
public class QueryParameter
{
    public string Name { get; set; }

    public DbType DataType { get; set; }

    public object DefaultValue { get; set; }

    public QueryParameter(string name, DbType dataType, object defaultValue = null)
    {
        Name = name;
        DataType = dataType;
        DefaultValue = defaultValue;
    }
}

public enum ParameterDataType
{
    //
    // Summary:
    //     A Boolean data type that represents a true or false condition.
    Boolean,
    //
    // Summary:
    //     A DateTime data type that represents the date and time.
    DateTime,
    //
    // Summary:
    //     A Float data type that represents a floating point decimal value.
    Float,
    //
    // Summary:
    //     An Integer data type.
    Integer,
    //
    // Summary:
    //     A String data type that represents an array of characters.
    String
}