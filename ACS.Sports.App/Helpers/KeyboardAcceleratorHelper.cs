#if WINDOWS
using Microsoft.UI.Xaml.Input;
using Microsoft.Maui.Platform;
using Windows.System;
using Microsoft.UI.Xaml;
#endif

namespace ACS.Sports.App.Helpers
{
    public static class KeyboardAcceleratorHelper
    {
#if WINDOWS
        public static void RegisterCtrlS(object page, Action executeSaveCommand)
        {
            if (page is Microsoft.Maui.Controls.Page mauiPage &&
                mauiPage.Handler?.PlatformView is FrameworkElement nativeElement)
            {
                var accelerator = new Microsoft.UI.Xaml.Input.KeyboardAccelerator
                {
                    Key = VirtualKey.S,
                    Modifiers = VirtualKeyModifiers.Control
                };

                accelerator.Invoked += (s, args) =>
                {
                    executeSaveCommand?.Invoke();
                    args.Handled = true;
                };

                nativeElement.KeyboardAccelerators.Add(accelerator);
            }
        }
#endif
    }
}
