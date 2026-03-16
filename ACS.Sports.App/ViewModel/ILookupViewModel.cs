using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.App.ViewModel
{
    public interface ILookupViewModel
    {
        Task LoadLookupData();

        List<string> GetLookupDisplayColumns();

        void FilterLookupData(string searchText);

        object GetLookupData();

        string GetPageTitle();

        void ItemSelected(object selectedItem);
        Task DeleteItem();

        //Task DeleteItem(object item);
    }
}
