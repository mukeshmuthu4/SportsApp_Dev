#if WINDOWS
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ACS.DPWorld.LMS
{
    public static class TextPrinter
    {
        private static StringCollection InstalledPrinters
        {
            get
            {
                int Padding64Bit = 4;
                int sizeofstruct;
                // Note: The call to get the size of the buffer required for level 5 does not work properly on NT platforms.
                const int Level = 4;
                // PRINTER_INFO_4 is 12 or 24 bytes in size depending on the architecture.
                if (IntPtr.Size == 8)
                {
                    sizeofstruct = (IntPtr.Size * 2) + (sizeof(int) * 1) + Padding64Bit;
                }
                else
                {
                    sizeofstruct = (IntPtr.Size * 2) + (sizeof(int) * 1);
                }

                int PRINTER_ENUM_LOCAL = 0x00000002;
                int PRINTER_ENUM_CONNECTIONS = 0x00000004;

                int bufferSize;
                int count;
                EnumPrinters(PRINTER_ENUM_LOCAL | PRINTER_ENUM_CONNECTIONS, null, Level, IntPtr.Zero, 0, out bufferSize, out _);

                IntPtr buffer = Marshal.AllocCoTaskMem(bufferSize);
                int returnCode = EnumPrinters(PRINTER_ENUM_LOCAL | PRINTER_ENUM_CONNECTIONS, null, Level, buffer, bufferSize, out _, out count);
                var array = new string[count];

                if (returnCode == 0)
                {
                    Marshal.FreeCoTaskMem(buffer);
                    throw new Win32Exception();
                }

                for (int i = 0; i < count; i++)
                {
                    // The printer name is at offset 0
                    //
                    IntPtr namePointer = (IntPtr)Marshal.ReadIntPtr((IntPtr)(checked((long)buffer + i * sizeofstruct)));
                    array[i] = Marshal.PtrToStringAuto(namePointer)!;
                }

                Marshal.FreeCoTaskMem(buffer);

                return null;// new StringCollection(array);
            }
        }

        //public static List<string> GetAllPrinterNames()
        //{
        //    List<string> result = new List<string>();
        //    foreach (string printerName in PrinterSettings.InstalledPrinters)
        //    {
        //        result.Add(printerName);
        //    }

        //    return result;
        //}

        public static void PrintFile(string printerName, string fileName)
        {
            //PrinterSettings pd = new PrinterSettings();
            //pd.PrinterName = printerName;

            // RawPrinterHelper.SendStringToPrinter(pd.PrinterName, dataToPrint);
            SendFileToPrinter(printerName, fileName);
        }

        // Structure and API declarions:
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct DOCINFOW
        {
            [MarshalAs(UnmanagedType.LPWStr)]
            public string pDocName;
            [MarshalAs(UnmanagedType.LPWStr)]
            public string pOutputFile;
            [MarshalAs(UnmanagedType.LPWStr)]
            public string pDataType;
        }

        [DllImport("winspool.Drv", EntryPoint = "OpenPrinterW", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool OpenPrinter(string src, ref IntPtr hPrinter, long pd);
        [DllImport("winspool.Drv", EntryPoint = "ClosePrinter", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool ClosePrinter(IntPtr hPrinter);
        [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterW", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool StartDocPrinter(IntPtr hPrinter, Int32 level, ref DOCINFOW pDI);
        [DllImport("winspool.Drv", EntryPoint = "EndDocPrinter", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool EndDocPrinter(IntPtr hPrinter);
        [DllImport("winspool.Drv", EntryPoint = "StartPagePrinter", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool StartPagePrinter(IntPtr hPrinter);
        [DllImport("winspool.Drv", EntryPoint = "EndPagePrinter", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool EndPagePrinter(IntPtr hPrinter);
        [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, Int32 dwCount, ref Int32 dwWritten);

        [DllImport("winspool.Drv", EntryPoint = "EnumPrintersW", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern int EnumPrinters(int flags, string name, int level, IntPtr pPrinterEnum, int cbBuf, out int pcbNeeded, out int pcReturned);

        // SendBytesToPrinter()
        // When the function is given a printer name and an unmanaged array of  
        // bytes, the function sends those bytes to the print queue.
        // Returns True on success or False on failure.
        public static bool SendBytesToPrinter(string szPrinterName, IntPtr pBytes, Int32 dwCount)
        {
            IntPtr hPrinter = default(IntPtr);
            // The printer handle.
            Int32 dwError = default(Int32);
            // Last error - in case there was trouble.
            DOCINFOW di = new DOCINFOW();
            // Describes your document (name, port, data type).
            Int32 dwWritten = default(Int32);
            // The number of bytes written by WritePrinter().
            bool bSuccess = false;
            // Your success code.

            // Set up the DOCINFO structure.
            var _with1 = string.IsNullOrEmpty(di.pDocName);
            var _with2 = string.IsNullOrEmpty(di.pDataType);
            // Assume failure unless you specifically succeed.
            bSuccess = false;
            if (OpenPrinter(szPrinterName, ref hPrinter, 0))
            {
                if (StartDocPrinter(hPrinter, 1, ref di))
                {
                    if (StartPagePrinter(hPrinter))
                    {
                        // Write your printer-specific bytes to the printer.
                        bSuccess = WritePrinter(hPrinter, pBytes, dwCount, ref dwWritten);
                        EndPagePrinter(hPrinter);
                    }
                    EndDocPrinter(hPrinter);
                }
                ClosePrinter(hPrinter);
            }
            // If you did not succeed, GetLastError may give more information
            // about why not.
            if (bSuccess == false)
            {
                dwError = Marshal.GetLastWin32Error();
            }
            return bSuccess;
        }

        // SendFileToPrinter()
        // When the function is given a file name and a printer name, 
        // the function reads the contents of the file and sends the
        // contents to the printer.
        // Presumes that the file contains printer-ready data.
        // Shows how to use the SendBytesToPrinter function.
        // Returns True on success or False on failure.
        public static bool SendFileToPrinter(string szPrinterName, string szFileName)
        {
            // Open the file.
            using (FileStream fs = new FileStream(szFileName, FileMode.Open))
            {
                // Create a BinaryReader on the file.
                BinaryReader br = new BinaryReader(fs);
                // Dim an array of bytes large enough to hold the file's contents.
                byte[] bytes = new byte[fs.Length + 1];
                bool bSuccess = false;
                // Your unmanaged pointer.
                IntPtr pUnmanagedBytes = default(IntPtr);
                int count = (int)fs.Length;
                // Read the contents of the file into the array.
                bytes = br.ReadBytes(count);
                // Allocate some unmanaged memory for those bytes.
                pUnmanagedBytes = Marshal.AllocCoTaskMem(count);
                // Copy the managed byte array into the unmanaged array.
                Marshal.Copy(bytes, 0, pUnmanagedBytes, count);
                // Send the unmanaged bytes to the printer.
                bSuccess = SendBytesToPrinter(szPrinterName, pUnmanagedBytes, count);
                // Free the unmanaged memory that you allocated earlier.
                Marshal.FreeCoTaskMem(pUnmanagedBytes);
                return bSuccess;
            }
        }


        // SendFileToPrinter()

        // When the function is given a string and a printer name,
        // the function sends the string to the printer as raw bytes.
        public static bool SendStringToPrinter(string szPrinterName, string szString)
        {
            var bytes = Encoding.GetEncoding("iso-8859-1").GetBytes(szString);//Encoding.GetBytes(szString);
            int count = bytes.Length;
            IntPtr pUnmanagedBytes = default(IntPtr);

            // Allocate some unmanaged memory for those bytes.
            pUnmanagedBytes = Marshal.AllocCoTaskMem(count);
            // Copy the managed byte array into the unmanaged array.
            Marshal.Copy(bytes, 0, pUnmanagedBytes, count);
            // Send the unmanaged bytes to the printer.
            var bSuccess = SendBytesToPrinter(szPrinterName, pUnmanagedBytes, count);
            // Free the unmanaged memory that you allocated earlier.
            Marshal.FreeCoTaskMem(pUnmanagedBytes);

            return bSuccess;
        }

    }
}
#endif