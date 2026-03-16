namespace ACS.Sports.App.Models;

public class BaseResult
{
	public BaseResult()
	{
        IsSuccess = true;
        Message = "Record Saved Successfully";
    }
    public int TransactionID { get; set; }
    public string Message { get; set; }

    public bool IsSuccess { get; set; }

    public string PrintContent { get; set; }
}