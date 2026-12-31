using Mc.CatCoupon.Entity;
//using Mc.CatCoupon.Enum;
using Mc.CatCoupon.Job.Repository;
using Mc.CatCoupon.Util;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using System.Data;

namespace Mc.CatCoupon.Job
{
    public class OpRecordListService : IExportService
    {
        #region 初始化
        /// <summary>
        /// 猫管家操作记录仓储
        /// </summary>
        private CatOperationRecordRespository catOperationAsync
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CatOperationRecordRespository>(); }
        }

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

        #region 导出
        /// <summary>
        /// 猫管家券操作列表导出
        /// </summary>
        /// <returns></returns>
        async Task IExportService.Export(ExportExcel item)
        {
            if (item.ExportExcelType != ExportExcelType.OpRecordList) { return; }

            //判断查询条件是否存在
            if (string.IsNullOrEmpty(item.FilterExp))
            {
                item.Desc = "未检测到查询条件";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }

            //检查此任务是否已经执行过
            if (await ExportCore.GetInstance.CheckExportIn(item.ID))
            {
                return;
            }

            //把当前任务状态改为导出中
            await ExportCore.GetInstance.ExportIn(item).ConfigureAwait(false);

            DateTime dt = DateTime.Now;
            SaveRelativePath = string.Empty;
            SaveAbsolutePath = ConfigHelper.ExportPath;
            SaveRelativePath = dt.Year + "/" + dt.Month + "/" + dt.Day + "/" + item.UID + "/CatOperationRecord/";
            TempPath = SaveRelativePath;

            #region 猫管家发券列表导出
            YaSuoFileName = "";
            //压缩文件名称
            YaSuoFileName = Mc.Util.GUDIHelper.GetBy16();
            //获取存储目录的相对路径
            SaveRelativePath += "Release/" + YaSuoFileName + "/";
            //获取存储目录的绝对路径
            SaveAbsolutePath += SaveRelativePath;
            //获取导出文件临时存放路径
            TempPath += YaSuoFileName + "/";
            //取得查询条件                        
            var filter1 = new BsonDocumentFilterDefinition<CatOperationRecord>(QueryDocument.Parse(item.FilterExp));
            //通过查询条件取得数据的总数量
            long count1 = await catOperationAsync.CountAsync(filter: filter1).ConfigureAwait(false);
            //判断是否存在数据
            if (count1 == 0)
            {
                item.Desc = "当前查询条件下无任何数据";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            //判断数据是否超过啦上限
            if (count1 > ConfigHelper.MaxExportCount)
            {
                item.Desc = "当前查询条件下得到的数据数量为：[" + count1 + "],已经超出导出数据最大值上限!";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            //取得获取数据的次数
            int PageSize1 = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count1) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));

            string fileName = string.Empty;

            try
            {
                #region 循环获取并生成Excel
                for (int i = 0; i < PageSize1; i++)
                {
                    //获取奖券记录
                    List<CatOperationRecord> cscList = await catOperationAsync.GetListAsync(filter: filter1, limit: ConfigHelper.SingleQueryCount, skip: i * ConfigHelper.SingleQueryCount, sort: CatOperationRecordRespository.Sort.Descending(nameof(Mc.CatCoupon.Entity.Util._id))).ConfigureAwait(false);
                    //判断是否存在奖券记录
                    if (cscList == null || cscList.Count == 0)
                    {
                        item.Desc = "当前查询条件下无任何数据";
                        await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                        break;
                    }

                    //Excel文件名称
                    fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    //生成DataTable
                    var dataTable = CardInfoDataTable(cscList);
                    //导出Excel
                    Mc.CatCoupon.Entity.Util.ExportExcel(dataTable, TempPath, fileName);
                    fileName = string.Empty;
                }
                #endregion

                if (!ExportCore.GetInstance.IsFileExits(TempPath))
                {
                    item.Desc = "生成失败，异常原因：【服务器异常】";
                    await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                fileName = YaSuoJieYa.YaSuoFiles(SaveAbsolutePath, TempPath);
                if (File.Exists(SaveAbsolutePath + fileName))
                {
                    item.Desc = ".";
                    //删除临时导出目录
                    Mc.CatCoupon.Entity.Util.DeleteFolder(TempPath);
                }
                else
                {
                    item.Desc = "..";
                    fileName = YaSuoJieYa.YaSuoFiles(SaveAbsolutePath, TempPath);
                }
                var uploadFilePath = SaveAbsolutePath + fileName;
                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ConfigHelper.Site_Upload, "CatCoupon", uploadFilePath);

                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "猫管家券操作记录_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".zip";
                    //修改导出状态
                    item.Desc = "导出成功" + item.Desc;
                    item.DownloadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await ExportCore.GetInstance.Success(item);
                }
                else
                {
                    item.Desc = "生成失败，异常原因：【" + uploadResult.Item1 + "】";
                    await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                }       
            }
            catch (Exception ex)
            {
                item.Desc = "生成失败，异常原因：【" + ex.ToString() + "】";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
            }

            #endregion

            TempPath = ConfigHelper.ExportPath;
        }

        #region 生成猫管家发券列表DataTable

        /// <summary>
        /// 生成猫管家发券列表DataTable
        /// </summary>
        /// <param name="lrList">导出任务类型</param>
        /// <returns></returns>
        private DataTable CardInfoDataTable(List<CatOperationRecord> infoList)
        {
            DataTable table = new DataTable();

            table.Columns.Add("编号", typeof(string));
            table.Columns.Add("券编号", typeof(string));
            table.Columns.Add("券名称", typeof(string));
            table.Columns.Add("发券方", typeof(string));
            table.Columns.Add("发券方名称", typeof(string));
            table.Columns.Add("操作类型", typeof(string));
            table.Columns.Add("操作数量", typeof(string));
            table.Columns.Add("操作时间", typeof(string));
            table.Columns.Add("操作人", typeof(string));

            foreach (var item in infoList)
            {
                DataRow row = table.NewRow();
                row["编号"] = item.ID;
                row["券编号"] = item.CardVoucherRuleNO;
                row["券名称"] = item.CardVoucherRuleName;
                row["发券方"] = item.Verification == Mc.CatCoupon.Enum.VerificationType.ShopVerification ? "商户" : "商场";
                row["发券方名称"] = item.VerificationName;
                row["操作类型"] = item.OperatorType.Description();
                row["操作数量"] = item.OperatorTotal;
                row["操作时间"] = item.OperatTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["操作人"] = item.OperatorName;

                table.Rows.Add(row);
            }

            return table;
        }

        #endregion

        #endregion

    }
}
