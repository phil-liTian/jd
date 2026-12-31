using Mallcoo.Mall.Job.Service;
using Mallcoo.Mall.Task.Core;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System.Data;

namespace Mc.Mall.MP.Job
{
    /// <summary>
    /// 导出投放点数据
    /// </summary>
    public class DeliveryPointListService : BackgroundService
    {

        #region 调用Service
        private ExportExcelMethodService exportExcelSer = new ExportExcelMethodService();
        private DeliveryPointService deliveryPointSer = new DeliveryPointService();
        #endregion

        #region 定义变量

        /// <summary>
        /// 导出文件存放目录（临时目录）
        /// </summary>
        private static string TempPath = ConfigHelper.ExportPath;

        /// <summary>
        /// 存储目录(相对路径)
        /// </summary>
        private static string SaveRelativePath = string.Empty;

        /// <summary>
        /// 存储目录(绝对路径)
        /// </summary>
        private static string SaveAbsolutePath = string.Empty;

        private static string YaSuoFileName = string.Empty;
        #endregion

        private readonly ILogger<DeliveryPointListService> _logger;

        public DeliveryPointListService(ILogger<DeliveryPointListService> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("DeliveryPointListService running at: {time}", DateTimeOffset.Now);
                try
                {
                    await Export();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "DeliveryPointListService Error");
                }
                await Task.Delay((int)ConfigHelper.GenerateCodePDFTime, stoppingToken);
            }
        }

        #region 查询排队中的数据
        /// <summary>
        /// </summary>
        /// <returns></returns>
        private async Task Export()
        {
            var list = await exportExcelSer.GetList(Mc.Mall.Enum.ExportExcelType.DeliveryPointList);
            if (list != null && list.Count > 0)
            {
                if (!Directory.Exists(ConfigHelper.ExportPath))
                {
                    Directory.CreateDirectory(ConfigHelper.ExportPath);
                }
                try
                {
                    foreach (var item in list)
                    {
                        if (string.IsNullOrEmpty(item.FilterExp))
                        {
                            await exportExcelSer.Failure(id: item.ID, desc: "未检测到查询条件");
                            continue;
                        }
                        //把数据改为导出中 如果更改失败则不管说明有线程在进行中
                        var isExportIn = await exportExcelSer.CheckExportIn(id: item.ID);
                        if (!isExportIn)
                        {
                            continue;
                        }

                        DateTime dt = DateTime.Now;
                        SaveRelativePath = string.Empty;
                        SaveAbsolutePath = ConfigHelper.ExportPath;
                        SaveRelativePath = dt.Year + "/" + dt.Month + "/" + dt.Day + "/" + item.UID + "/DeliveryPoint/";
                        TempPath = SaveRelativePath;


                        YaSuoFileName = "";
                        //压缩文件名称
                        YaSuoFileName = Guid.NewGuid().ToString("N");
                        //获取存储目录的相对路径
                        SaveRelativePath += "Release/" + YaSuoFileName + "/";
                        //获取存储目录的绝对路径
                        SaveAbsolutePath += SaveRelativePath;
                        //获取导出文件临时存放路径
                        TempPath += YaSuoFileName + "/";

                        //取得查询条件                        
                        var filter = new BsonDocumentFilterDefinition<DeliveryPoint>(QueryDocument.Parse(item.FilterExp));
                        //通过查询条件取得数据的总数量
                        long count = await deliveryPointSer.TotalCount(filter: filter);
                        if (count < 1)
                        {
                            await exportExcelSer.Failure(id: item.ID, desc: "当前查询条件下无任何数据");
                            continue;
                        }
                        if (count > ConfigHelper.MaxExportCount)
                        {
                            var _desc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                            await exportExcelSer.Failure(id: item.ID, desc: _desc);
                            continue;
                        }

                        #region 导出小票二维码投放点记录
                        //取得获取数据的次数
                        int pageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));
                        string fileName = string.Empty;

                        try
                        {
                            #region 循环生成Excel
                            for (int i = 0; i < pageSize; i++)
                            {  //获取奖券记录
                                List<DeliveryPoint> deliveryList = await deliveryPointSer.GetDeliveryPointList(filter: filter, limit: ConfigHelper.SingleQueryCount, skip: i * ConfigHelper.SingleQueryCount);
                                if (deliveryList == null || deliveryList.Count < 1)
                                {
                                    var _desc = "当前查询条件下无任何数据";
                                    await exportExcelSer.Failure(id: item.ID, desc: _desc);
                                    continue;
                                }

                                //Excel文件名称
                                fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                                //生成DataTable
                                var dataTable = DeliveryPointDataTable(deliveryList);
                                //导出Excel
                                Mc.Web.Util.ExcelHelper.ExportExcel(dataTable, TempPath, fileName);
                                fileName = string.Empty;
                            }
                            #endregion

                            if (!IsFileExits())
                            {
                                var _desc = "生成失败，异常原因：【服务器异常】";
                                await exportExcelSer.Failure(id: item.ID, desc: _desc);
                                return;
                            }


                            var YaSuoFileName = "投放点_" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next();
                            fileName = YaSuoJieYa.OutYaSuoName(fileUrl: ConfigHelper.ExportPDFPath, filename: YaSuoFileName, directory: TempPath);
                            var yaSuoFilePath =Path.Combine(ConfigHelper.ExportPDFPath ,fileName);


                            #region 上传指定目录
                            var ossKey = "PDFDeliveryPointFile";
                            var ossFileName = fileName;
                            var uploadUrl = ConfigHelper.Site_Upload3;
                            if (!uploadUrl.EndsWith("/"))
                            {
                                uploadUrl = uploadUrl + "/";
                            }
                            var uploadResult = MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl: uploadUrl, folder: "public", filePath: yaSuoFilePath, authType: MultiMedia.Upload.Client.Core.Enum.AuthType.Secret);
                            if (string.IsNullOrEmpty(uploadResult.Item1))
                            {
                                //上传成功
                                await exportExcelSer.Success(id: item.ID, desc: "导出成功", downLoadUrl: uploadResult.Item2);
                            }
                            else
                            {
                                var _desc = "上传文件到服务器失败";
                                await exportExcelSer.Failure(id: item.ID, desc: _desc);
                                return;
                            }
                            if (System.IO.File.Exists(yaSuoFilePath))
                            {
                                System.IO.File.Delete(yaSuoFilePath);
                            }
                            #endregion
                            //临时文件地址
                            var _directoryPath = TempPath;
                            //删除生成的PDF文件
                            try
                            {
                                if (System.IO.Directory.Exists(_directoryPath))
                                {
                                    Util.DeleteFolder(_directoryPath);
                                }
                            }
                            catch (Exception ex) {
                                _logger.LogError("DeleteFolder  Error", ex);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError("Generate Excel Error", ex);
                            await exportExcelSer.Failure(id: item.ID, desc: ex.Message);
                        }

                        #endregion

                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError("Export Error", ex);
                }
            }
        }


        #endregion

        // <summary>
        /// 导出投放
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private DataTable DeliveryPointDataTable(List<DeliveryPoint> list)
        {
            DataTable table = new DataTable();
            table.Columns.Add("商户ID", typeof(string));
            table.Columns.Add("投放名称", typeof(string));
            table.Columns.Add("投放数量", typeof(int));
            foreach (var item in list)
            {
                DataRow row = table.NewRow();
                row["商户ID"] = item.ThirdPartyID;
                row["投放名称"] = item.ThirdPartyName;
                row["投放数量"] = item.StoreCount;
                table.Rows.Add(row);
            }
            return table;
        }

        private static bool IsFileExits()
        {
            return System.IO.Directory.Exists(TempPath) && System.IO.Directory.GetFiles(TempPath, "*.xls").Length > 0;
        }
    }
}
