#if WINDOWS
using WinRT.Interop;
using ACS.Sports.App.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Printing;
using Windows.Graphics.Printing;

namespace ACS.Sports.App.Platforms.Windows.Services
{
    public class PrintService : IPrintService
    {
        private PrintManager _printManager;
        private PrintDocument _printDocument;
        private string _contentToPrint;
        private IPrintDocumentSource _printDocumentSource;
        private RichTextBlock _textBlock;

        public PrintService()
        {
            try
            {
                // Initialize the PrintManager and subscribe to events
                _printManager = PrintManager.GetForCurrentView();
                _printManager.PrintTaskRequested += PrintTaskRequested;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing PrintService: {ex.Message}");
            }
        }


        public async Task PrintAsync(string content)
        {
            var window = GetActiveWindow();
            if (window == null)
            {
                Console.WriteLine("Could not get active window");
                return;
            }

            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(window);

            bool success = Win32PrintDialogInterop.ShowPrintDialog(hwnd);
            if (success)
            {
                Console.WriteLine("Print dialog accepted");

                // Set the content to be printed
                _contentToPrint = content;
                _printDocument = new PrintDocument();
                _printDocumentSource = _printDocument.DocumentSource;

                // Start printing by invoking the print task
                await PrintManager.ShowPrintUIAsync();
            }
            else
            {
                Console.WriteLine("Print dialog canceled or failed");
            }
        }
        public async Task PrintHtmlContentAsync(string htmlContent)
        {
            var window = GetActiveWindow();
            if (window == null)
            {
                Console.WriteLine("Could not get active window");
                return;
            }

            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(window);

            bool success = Win32PrintDialogInterop.ShowPrintDialog(hwnd);
            if (success)
            {
                Console.WriteLine("Print dialog accepted");

                // Set the HTML content to be printed
                _contentToPrint = htmlContent;
                _printDocument = new PrintDocument();
                _printDocumentSource = _printDocument.DocumentSource;

                // Start printing by invoking the print task
                await PrintManager.ShowPrintUIAsync();
            }
            else
            {
                Console.WriteLine("Print dialog canceled or failed");
            }
        }

        private static Microsoft.UI.Xaml.Window GetActiveWindow()
        {
            var mauiWindow = Microsoft.Maui.Controls.Application.Current?.Windows.FirstOrDefault();
            if (mauiWindow?.Handler?.PlatformView is not MauiWinUIWindow window)
            {
                return null;
            }
            return window;
        }

        private void PrintTaskRequested(PrintManager sender, PrintTaskRequestedEventArgs args)
        {
            var printTask = args.Request.CreatePrintTask("Print Sports Settings", sourceRequested =>
            {
                // Set the document source (this could be a page or print content)
                sourceRequested.SetSource(_printDocumentSource);
            });

            printTask.Completed += (sender, e) =>
            {
                if (e.Completion == PrintTaskCompletion.Submitted)
                {
                    Console.WriteLine("Printing submitted successfully.");
                }
                else if (e.Completion == PrintTaskCompletion.Canceled)
                {
                    Console.WriteLine("Printing was canceled.");
                }
                else
                {
                    Console.WriteLine("Printing failed.");
                }
            };

            // Set up pagination, preview, and actual content for printing
            _printDocument.Paginate += Paginate;
            _printDocument.GetPreviewPage += GetPreviewPage;
            _printDocument.AddPages += AddPages;
        }

        private void Paginate(object sender, PaginateEventArgs e)
        {
            _textBlock = new RichTextBlock
            {
                FontFamily = new FontFamily("Arial"),
                FontSize = 12,
                TextWrapping = Microsoft.UI.Xaml.TextWrapping.Wrap,
                Width = e.PrintTaskOptions.GetPageDescription(0).PageSize.Width,
                Height = e.PrintTaskOptions.GetPageDescription(0).PageSize.Height
            };

            foreach (var line in _contentToPrint.Split('\n'))
            {
                var paragraph = new Paragraph();
                paragraph.Inlines.Add(new Run { Text = line });
                _textBlock.Blocks.Add(paragraph);
            }

            // Set the page count for the preview
            _printDocument.SetPreviewPageCount(1, PreviewPageCountType.Final);
        }

        private void GetPreviewPage(object sender, GetPreviewPageEventArgs e)
        {
            _printDocument.SetPreviewPage(e.PageNumber, _textBlock);
        }

        private void AddPages(object sender, AddPagesEventArgs e)
        {
            _printDocument.AddPage(_textBlock);
            _printDocument.AddPagesComplete();
        }
    }
}
#endif
