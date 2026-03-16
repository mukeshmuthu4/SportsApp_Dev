using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.App.Helpers
{
    public interface IBluetoothPrinter
    {
        Task<List<string>> GetAvailablePrintersAsync();
        Task PrintToBluetoothPrinterAsync(string printerName, string content);
    }

}
