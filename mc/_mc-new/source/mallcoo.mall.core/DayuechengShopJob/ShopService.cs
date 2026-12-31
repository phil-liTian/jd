using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DayuechengShopJob
{
    public class ShopService : BackgroundService
    {
        private readonly ILogger<ShopService> _logger;

        public ShopService(ILogger<ShopService> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            ShopRepo shopRepo = RepositoryContainer.Resolve<ShopRepo>();

            while (!stoppingToken.IsCancellationRequested)
            {
                var data = new Dictionary<int, int>[]
                {
                    new Dictionary<int, int> { { 1, 10024 } },
                    new Dictionary<int, int> { { 2, 10023 } },
                    new Dictionary<int, int> { { 3, 12787 } },
                    new Dictionary<int, int> { { 4, 10025 } },
                    new Dictionary<int, int> { { 5, 10029 } },
                    new Dictionary<int, int> { { 6, 12786 } },
                    new Dictionary<int, int> { { 7, 12984 } },
                    new Dictionary<int, int> { { 9, 10026 } },
                    new Dictionary<int, int> { { 23, 10064 } },
                    new Dictionary<int, int> { { 26, 10201 } },
                    new Dictionary<int, int> { { 22, 13030 } },
                    new Dictionary<int, int> { { 10, 10669 } },
                    new Dictionary<int, int> { { 17, 10895 } },
                    new Dictionary<int, int> { { 14, 10911 } },
                    new Dictionary<int, int> { { 21, 11657 } },
                    new Dictionary<int, int> { { 20, 11403 } },
                    new Dictionary<int, int> { { 19, 13031 } },
                    new Dictionary<int, int> { { 24, 13032 } },
                    new Dictionary<int, int> { { 27, 13033 } },
                    new Dictionary<int, int> { { 28, 12289 } },
                    new Dictionary<int, int> { { 30, 11703 } },
                    new Dictionary<int, int> { { 32, 11843 } },
                    new Dictionary<int, int> { { 31, 12812 } },
                    new Dictionary<int, int> { { 33, 12983 } },
                    new Dictionary<int, int> { { 34, 11999 } },
                    new Dictionary<int, int> { { 36, 12291 } },
                    new Dictionary<int, int> { { 35, 12986 } },
                    new Dictionary<int, int> { { 38, 12596 } },
                    new Dictionary<int, int> { { 37, 12631 } },
                    new Dictionary<int, int> { { 40, 12353 } },
                    new Dictionary<int, int> { { 41, 12575 } },
                    new Dictionary<int, int> { { 50, 12830 } },
                    new Dictionary<int, int> { { 44, 12790 } },
                    new Dictionary<int, int> { { 51, 12985 } },
                    new Dictionary<int, int> { { 25, 10029 } }
                };


                 int totalExistingCount = 0;
                int totalNewCount = 0;

                string excelFolder = Path.Combine(Directory.GetCurrentDirectory(), "excel");
                string[] excelFiles = Directory.GetFiles(excelFolder, "*.xlsx");

                foreach (string excelFile in excelFiles)
                {
                    _logger.LogInformation($"Processing file: {Path.GetFileName(excelFile)}");
                    
                    int fileExistingCount = 0;
                    int fileNewCount = 0;

                    foreach (var row in ReadExcelRows(excelFile))
                    {
                        int marketId = int.Parse(row[1]); // 假设第二列是market_id
                        string name = row[2]; // 假设第三列是name
                        string shopNo = row[10]; // 假设第11列是shop_no

                        // 查找对应的MallID
                        var mallId = data.FirstOrDefault(d => d.ContainsKey(marketId))?.Values.FirstOrDefault();

                        if (mallId.HasValue && mallId > 10000)
                        {
                            // 查询Shop表
                            var existingShop = await shopRepo.GetAsync(s => s.MallID == mallId.Value && s.ShopCode == shopNo);

                            if (existingShop != null)
                            {
                                // 记录存在
                                fileExistingCount++;
                                _logger.LogInformation($"Existing shop found: MallID={mallId}, ShopCode={shopNo}");
                            }
                            else
                            {
                                // 新增Shop数据
                                var newShop = new Shop
                                {
                                    MallID = mallId.Value,
                                    Name = name,
                                    ShopCode = shopNo,
                                    UpdateTime = DateTime.Now,
                                    Updator = "dayuecheng",
                                    UpdatorID = 0,
                                    CreateTime = DateTime.Now,
                                    Creator = "dayuecheng",
                                    CreatorID = 0,
                                    ShelfOff = true,
                                    Status = 0,
                                    OpStatus = Mc.Mall.Enum.OperatingStatus.Close,
                                    IsShowMP = false
                                };
                                try
                                {

                                    await shopRepo.InsertAsync(newShop);
                                }
                                catch (Exception ex)
                                {

                                }
                                fileNewCount++;
                                _logger.LogInformation($"New shop added: MallID={mallId}, ShopCode={shopNo}");
                            }
                        }
                    }

                    totalExistingCount += fileExistingCount;
                    totalNewCount += fileNewCount;
                    _logger.LogInformation($"File processing complete. Existing shops: {fileExistingCount}, New shops: {fileNewCount}");
                }

                _logger.LogInformation($"All files processed. Total existing shops: {totalExistingCount}, Total new shops: {totalNewCount}");

                // 等待一段时间后再次执行（例如，每天执行一次）
                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
            }
        }

        // 读取Excel的每一行数据
        private static IEnumerable<string[]> ReadExcelRows(string filePath)
        {
            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[0]; // 假设我们只处理第一个工作表
                int rowCount = worksheet.Dimension.Rows;
                int colCount = worksheet.Dimension.Columns;

                for (int row = 2; row <= rowCount; row++) // 假设第一行是标题，从第二行开始
                {
                    var cellValues = new string[colCount];
                    for (int col = 1; col <= colCount; col++)
                    {
                        cellValues[col - 1] = worksheet.Cells[row, col].Value?.ToString() ?? string.Empty;
                    }
                    yield return cellValues;
                }
            }
        }
    }
}
