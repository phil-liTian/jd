

using PuppeteerSharp;
using Mallcoo.Mall.BaseRepository;

using System.Diagnostics;
using PdfSharpCore.Pdf;
using PdfSharpCore;
using Microsoft.AspNetCore.Html;
using VetCV.HtmlRendererCore.PdfSharpCore;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf.IO;
using System.Drawing;
using PdfSharpCore.Pdf.IO.enums;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.IO.Compression;

namespace Mc.Mall.MP.Job
{
    /// <summary>
    /// HTML代码转换为图片的公共类
    /// </summary>
    public class HtmlToPicHelper
    {
        private static ILogger _logger = RepositoryContainer.Resolve<ILoggerFactory>().CreateLogger("HtmlToPicHelper");
        public async static Task<byte[]> ConverHTML(string htmlContent)
        {
            try
            {

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError("ConverHTML", ex);
                throw;
            }

        }
        public static async Task<byte[]> ConvertHtmlToImageAsync(string htmlContent)
        {
            string projectDir = AppDomain.CurrentDomain.BaseDirectory;
            string zipFilePath = Path.Combine(projectDir, "chrome-linux64.zip");
            string extractDir = Path.Combine(projectDir, "chrome-linux64");
            string chromeExecutablePath = Path.Combine(extractDir, "chrome-linux64", "chrome");
            try
            {
                EnsureChromiumExtracted(zipFilePath, extractDir);


                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {

                    var browserFetcher = new BrowserFetcher();
                    await browserFetcher.DownloadAsync();
                }
                else
                {
                    // 在非 Windows 系统上使用本地 Chromium
                    Console.WriteLine("Detected non-Windows OS. Using local Chromium.");
                    EnsureChromiumExtracted(zipFilePath, extractDir);
                }

                using var browser = await Puppeteer.LaunchAsync(new LaunchOptions
                {
                    Headless = true,
                    ExecutablePath = chromeExecutablePath,
                    Args = new[] { "--no-sandbox", "--disable-setuid-sandbox" }
                });
                using var page = await browser.NewPageAsync();

                await page.SetContentAsync(htmlContent);

                return await page.ScreenshotDataAsync(new ScreenshotOptions
                {
                    FullPage = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("ConvertHtmlToImageAsync", ex);
                throw;
            }

        }
        private static object obj = new object();

        public static byte[] ConverPic(string htmlPath)
        {

            return ConvertHtmlToImageAsync(htmlPath).GetAwaiter().GetResult();

        }
        static void EnsureChromiumExtracted(string zipFilePath, string extractDir)
        {
            // 检查目录是否存在
            if (!Directory.Exists(extractDir))
            {
                ZipFile.ExtractToDirectory(zipFilePath, extractDir);
            }
            else
            {
                Console.WriteLine("Chromium directory already exists.");
            }
        }
    }


}