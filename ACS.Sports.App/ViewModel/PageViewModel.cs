using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.App.ViewModel;
public partial class PageViewModel : ObservableObject
{
    public static PageViewModel Current { get; set; }

    [ObservableProperty]
    bool isBusy = false;

    static PageViewModel()
    {
        RecreateObject();
    }

    public bool SetProcessIsBusy()
    {
        var r = IsBusy;

        IsBusy = true;
        return r;
    }

    public static void RecreateObject()
    {
        Current = new PageViewModel();
    }
}