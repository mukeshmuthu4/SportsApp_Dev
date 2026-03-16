using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.App.Controls
{
    public delegate void ACSDataGridValidateEventHandler(object sender, ACSDataGridValidateEventArgs e);

    public class ACSDataGridValidateEventArgs : EventArgs
    {
        public ACSDataGridValidateEventArgs()
        {
            Cancel = false;
        }

        public int Row { get; set; }

        public DataRowView RowView { get; set; }

        public int Col { get; set; }

        public bool Cancel { get; set; }
    }
}
