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
    public class RecordListService : IExportService
    {
        #region 初始化
        /// <summary>
        /// 猫管家发券记录仓储
        /// </summary>
        private CatSendCouponRecordRespository catSendAsync
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CatSendCouponRecordRespository>(); }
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
            if (item.ExportExcelType != ExportExcelType.RecordList) { return; }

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

            var filter1 = new BsonDocumentFilterDefinition<CatSendCouponRecord>(QueryDocument.Parse(item.FilterExp));
            //通过查询条件取得数据的总数量
            long count1 = await catSendAsync.CountAsync(filter: filter1).ConfigureAwait(false);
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
            //取得获取数据的次数，每次生成一个EXCEL
            int totalPage = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count1) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));

            string fileName = string.Empty;
            var getDataPageSize = 1000;//去数据库每次取1000条
            try
            {
                #region 循环获取并生成Excel,每次生成一个Excel文件
                var lastId = 0l;
                for (int i = 0; i < totalPage; i++)
                {
                    //获取奖券记录
                    var cscList = new List<CatSendCouponRecord>();
                    //本次Excel获取的数据量，基本都是SingleQueryCount，如50000
                    var getDataCount = (long)ConfigHelper.SingleQueryCount;
                    if (i == totalPage - 1)//最后一次可能不是整的
                    {
                        getDataCount = count1 % ConfigHelper.SingleQueryCount;
                    }
                    //每次去数据库查1000条数据，分页读取,用lastid方式，skip大数据量有性能问题
                    var getDataTotalPage = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(getDataCount) / Convert.ToDouble(getDataPageSize)));
                    for (var j = 0; j < getDataTotalPage; j++)
                    {
                        var tempCscList = await catSendAsync.GetPageListAsync(filter1, item.MallID, lastId, getDataPageSize).ConfigureAwait(false);
                        if (tempCscList != null && tempCscList.Count > 0)
                        {
                            cscList.AddRange(tempCscList);
                            lastId = tempCscList[tempCscList.Count - 1].ID;
                        }
                    }

                    //判断是否存在奖券记录
                    if (cscList.Count == 0)
                    {
                        item.Desc = "当前查询条件下无任何数据";
                        await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                        break;
                    }

                    cscList.Sort((x, y) => -x.ID.CompareTo(y.ID));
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
                    var ossFileName = "猫管家发券记录_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".zip";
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
        private DataTable CardInfoDataTable(List<CatSendCouponRecord> infoList)
        {
            DataTable table = new DataTable();

            table.Columns.Add("编号", typeof(string));
            table.Columns.Add("发券组", typeof(string));
            table.Columns.Add("券编号", typeof(string));
            table.Columns.Add("券名称", typeof(string));
            //table.Columns.Add("券码", typeof(string));
            table.Columns.Add("券明细编号", typeof(long));
            table.Columns.Add("发券方", typeof(string));
            table.Columns.Add("发券方名称", typeof(string));
            table.Columns.Add("发券方式", typeof(string));
            //table.Columns.Add("用户昵称", typeof(string));
            table.Columns.Add("用户手机号", typeof(string));
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("发放时间", typeof(string));
            table.Columns.Add("发放人", typeof(string));
            table.Columns.Add("发放备注", typeof(string));
            table.Columns.Add("发放结果", typeof(string));

            foreach (var item in infoList)
            {
                DataRow row = table.NewRow();
                row["编号"] = item.ID;
                row["发券组"] = item.FreezeID;
                row["券编号"] = item.CardVoucherRuleNO;
                row["券名称"] = item.CardVoucherRuleName;
                //row["券码"] = item.VCode;
                row["券明细编号"] = item.CouponID;
                row["发券方"] = item.Verification == Mc.CatCoupon.Enum.VerificationType.ShopVerification ? "商户" : "商场";
                row["发券方名称"] = item.VerificationName;
                row["发券方式"] = item.SendCouponType == Mc.CatCoupon.Enum.CatSendCouponType.None ? "--" : item.SendCouponType.Description();
                //row["用户昵称"] = item.NickName;
                row["用户手机号"] = (item.UserPhone != null && item.UserPhone.Length > 8) ? (item.UserPhone.Substring(0, 3) + "****" + item.UserPhone.Substring(7)) : item.UserPhone;
                row["会员卡号"] = item.UserCard;
                row["发放时间"] = item.OperateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["发放人"] = item.OperatorName;
                row["发放备注"] = item.SendRemark;
                row["发放结果"] = item.SendResult;

                table.Rows.Add(row);
            }

            return table;
        }

        #endregion

        #endregion
    }
}
