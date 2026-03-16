using ACS.Sports.App;
using ACS.Sports.App.Controls;
using ACS.Sports.App.Pages;
using ACS.Sports.App.Pages.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.App.Helpers
{
    public static class AppFlyoutHelper
    {
        public async static Task AddFlyoutMenusDetails()
        {
            if (DeviceInfo.Platform == DevicePlatform.WinUI)
            {
                await AddFlyoutDesktopMenuDetails();
            }

        }

        //private async static Task AddFlyoutDesktopMenuDetails()
        //{
        //    //AppShell.Current.FlyoutHeader = new ACSFlyoutHeaderControl();
        //    AppShell.Current.FlyoutBehavior = FlyoutBehavior.Flyout;
        //    //AppShell.Current.FlyoutBackdrop = new SolidColorBrush(Color.FromArgb("#589AC1"));

        //    var mainMenu = AppShell.Current.Items.Where(f => f.Route == nameof(MainMenu)).FirstOrDefault();
        //    if (mainMenu != null) AppShell.Current.Items.Remove(mainMenu);

        //    var loginPage = AppShell.Current.Items.Where(f => f.Route == "LoginPage").FirstOrDefault();
        //    if (loginPage != null) AppShell.Current.Items.Remove(loginPage);

        //    //var mastersMenu = new ShellContent
        //    //{
        //    //    // Icon = "dashboard.png",
        //    //    Title = "Masters",
        //    //    ContentTemplate = new DataTemplate(typeof(DesktopDashboardPage))
        //    //};
        //    //mastersMenu.MenuItems.Add(new MenuItem ()
        //    //{
        //    //    Text = "Games"
        //    //});
        //    //mastersMenu.MenuItems.Add(new MenuItem()
        //    //{
        //    //    Text = "Age Group"
        //    //});

        //    var flyoutItem = new FlyoutItem()
        //    {
        //        Title = "Main Menu",
        //        Route = nameof(MainMenu),
        //        FlyoutItemIsVisible = true,
        //        FlyoutDisplayOptions = FlyoutDisplayOptions.AsMultipleItems,
        //        Items =
        //        {
        //            new ShellContent
        //            {
        //               // Icon = "dashboard.png",
        //                Title = "Dashboard",
        //                ContentTemplate = new DataTemplate(typeof(DesktopDashboardPage)),
        //            },

        //            new ShellContent
        //            {
        //               // Icon = "dashboard.png",
        //                Title = "Mainmenu",
        //                ContentTemplate = new DataTemplate(typeof(MainMenu)),
        //            },


        //            new ShellContent
        //            {
        //                   // Icon = "reprint_barcode.png",
        //                Title = "Age Group Master",
        //                ContentTemplate = new DataTemplate(typeof(AgeGroupMaster)),
        //            },


        //            new ShellContent
        //            {
        //                   // Icon = "donation.png",
        //                Title = "Games Master",
        //                ContentTemplate = new DataTemplate(typeof(GamesMaster)),
        //            },



        //        }

        //    };

        //    if (!AppShell.Current.Items.Contains(flyoutItem))
        //    {
        //        AppShell.Current.Items.Add(flyoutItem);
        //        if (DeviceInfo.Platform == DevicePlatform.WinUI)
        //        {
        //            AppShell.Current.Dispatcher.Dispatch(async () =>
        //            {
        //                await Shell.Current.GoToAsync($"//{nameof(MainMenu)}");
        //            });
        //        }
        //        else
        //        {
        //            await Shell.Current.GoToAsync($"//{nameof(MainMenu)}");
        //        }
        //    }
        //}
        private async static Task AddFlyoutDesktopMenuDetails()
        {
            AppShell.Current.FlyoutBehavior = FlyoutBehavior.Flyout;

            // Remove existing MainMenu and LoginPage if they exist
            var mainMenu = AppShell.Current.Items.FirstOrDefault(f => f.Route == nameof(MainMenu));
            if (mainMenu != null) AppShell.Current.Items.Remove(mainMenu);

            var loginPage = AppShell.Current.Items.FirstOrDefault(f => f.Route == "LoginPage");
            if (loginPage != null) AppShell.Current.Items.Remove(loginPage);

            // Main Menu
            var flyoutItem = new FlyoutItem
            {
                Title = "Main Menu",
                Route = nameof(MainMenu),
                FlyoutDisplayOptions = FlyoutDisplayOptions.AsMultipleItems,
                Items =
        {
            new ShellContent
            {
                Title = "Dashboard",
                ContentTemplate = new DataTemplate(typeof(DesktopDashboardPage)),
            },
            new ShellContent
            {
                Title = "Mainmenu",
                ContentTemplate = new DataTemplate(typeof(MainMenu)),
            }
        }
            };

            // Masters
            var masters = new FlyoutItem
            {
                Title = "Masters",
                FlyoutDisplayOptions = FlyoutDisplayOptions.AsMultipleItems,
                Items =
        {
            new ShellContent { Title = "Age Group Master", ContentTemplate = new DataTemplate(typeof(AgeGroupMaster)) },
            new ShellContent { Title = "Games Master", ContentTemplate = new DataTemplate(typeof(GamesMaster)) },
            new ShellContent { Title = "Competition Masters", ContentTemplate = new DataTemplate(typeof(CompetitionMaster)) },
            new ShellContent { Title = "Participant Master", ContentTemplate = new DataTemplate(typeof(ParticipantMaster)) },
            new ShellContent { Title = "State Master", ContentTemplate = new DataTemplate(typeof(StateMaster)) },
            new ShellContent { Title = "City Master", ContentTemplate = new DataTemplate(typeof(CityMaster)) }
        }
            };

            // Reports
            var reports = new FlyoutItem
            {
                Title = "Reports",
                FlyoutDisplayOptions = FlyoutDisplayOptions.AsMultipleItems,
                Items =
        {
            new ShellContent { Title = "Participant List", ContentTemplate = new DataTemplate(typeof(ParticipantList)) },
            new ShellContent { Title = "Result Report", ContentTemplate = new DataTemplate(typeof(ReportResult)) },
            new ShellContent { Title = "Certificate", ContentTemplate = new DataTemplate(typeof(Certificate)) },
            new ShellContent { Title = "All Participants", ContentTemplate = new DataTemplate(typeof(AllParticipantList)) },
            new ShellContent { Title = "District Points List", ContentTemplate = new DataTemplate(typeof(DistrictWisePointsList)) },
            new ShellContent { Title = "District Participant List", ContentTemplate = new DataTemplate(typeof(DistrictParticipantList)) },
            new ShellContent { Title = "Score Card", ContentTemplate = new DataTemplate(typeof(ScoreCard)) },
            new ShellContent { Title = "Event Status", ContentTemplate = new DataTemplate(typeof(EventStatus)) }
        }
            };

            // Manage
            var manage = new FlyoutItem
            {
                Title = "Participant Management",
                FlyoutDisplayOptions = FlyoutDisplayOptions.AsMultipleItems,
                Items =
        {
            new ShellContent { Title = "Import Participants", ContentTemplate = new DataTemplate(typeof(ImportParticipants)) },
            new ShellContent { Title = "Manage Participants", ContentTemplate = new DataTemplate(typeof(ManageParticipants)) }
        }
            };

            // Add everything only once
            if (!AppShell.Current.Items.Contains(flyoutItem))
            {
                AppShell.Current.Items.Add(flyoutItem);
                AppShell.Current.Items.Add(masters);
                AppShell.Current.Items.Add(reports);
                AppShell.Current.Items.Add(manage);
            }

            // Always navigate to MainMenu after login
            if (DeviceInfo.Platform == DevicePlatform.WinUI)
            {
                AppShell.Current.Dispatcher.Dispatch(async () =>
                {
                    await Shell.Current.GoToAsync($"//{nameof(MainMenu)}");
                });
            }
            else
            {
                await Shell.Current.GoToAsync($"//{nameof(MainMenu)}");
            }
        }

    }
}