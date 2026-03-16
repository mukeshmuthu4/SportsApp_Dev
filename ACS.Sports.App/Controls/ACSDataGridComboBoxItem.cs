using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.App.Controls
{
    public class ACSDataGridComboBoxItem
    {
        public string ItemText { get; set; }

        public string ItemValue { get; set; }

        public ACSDataGridComboBoxItem()
        {
            
        }

        public override string ToString()
        {
            return ItemText;
        }
    }
}
