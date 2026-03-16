namespace ACS.Sports.App.ServiceHelpers;

public class ParameterData 
{
	public ParameterData()
	{
		
	}
    public ParameterData(string name, string value)
    {
        Name = name;
        Value = value;
    }

    public string Name { get; set; }

    public string Value { get; set; }
}