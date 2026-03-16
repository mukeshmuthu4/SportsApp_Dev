using System;
using System.Runtime.InteropServices;

namespace ACS.Sports.App.Platforms.Windows.Services
{
    public class Win32PrintDialogInterop
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct PRINTDLG
        {
            public int lStructSize;
            public IntPtr hwndOwner;
            public IntPtr hDevMode;
            public IntPtr hDevNames;
            public IntPtr hDC;
            public int Flags;
            public short nFromPage;
            public short nToPage;
            public short nMinPage;
            public short nMaxPage;
            public short nCopies;
            public IntPtr hInstance;
            public IntPtr lCustData;
            public IntPtr lpfnPrintHook;
            public IntPtr lpfnSetupHook;
            public IntPtr lpPrintTemplateName;
            public IntPtr lpSetupTemplateName;
            public IntPtr hPrintTemplate;
            public IntPtr hSetupTemplate;
        }

        [DllImport("comdlg32.dll", SetLastError = true)]
        public static extern bool PrintDlg(ref PRINTDLG lppd);

        public static bool ShowPrintDialog(IntPtr hwnd)
        {
            PRINTDLG pd = new PRINTDLG
            {
                lStructSize = Marshal.SizeOf(typeof(PRINTDLG)),
                hwndOwner = hwnd,
                Flags = 0x00000002 | // PD_RETURNDC
                        0x00000004 | // PD_RETURNIC
                        0x00000008 | // PD_RETURNDEFAULT
                        0x00000040 | // PD_USEDEVMODECOPIESANDCOLLATE
                        0x00000200 | // PD_NOPAGENUMS
                        0x00001000,  // PD_NOSELECTION
                nFromPage = 1,
                nToPage = 1,
                nMinPage = 1,
                nMaxPage = 9999,
                nCopies = 1
            };

            return PrintDlg(ref pd);
        }
    }
}
