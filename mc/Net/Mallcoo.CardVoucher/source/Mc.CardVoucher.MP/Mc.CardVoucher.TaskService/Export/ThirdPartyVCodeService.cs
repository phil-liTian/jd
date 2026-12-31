using Mc.CardVoucher.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Driver;
using System.Threading.Tasks;
using Mc.CardVoucher.Entity;
using System.Data;
using Mc.CardVoucher.Enum;
using MongoDB.Repository;
using System.IO;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 导出第三方券记录任务
    /// </summary>
    public class ThirdPartyVCodeService : IExportService
    {
        #region 初始化

        /// <summary>
        /// 第三方券仓储
        /// </summary>
        private ThirdPartyVCodeRepositoryAsync thirdVCodera
        {
            get { return RepositoryContainer.Resolve<ThirdPartyVCodeRepositoryAsync>(); }
        }

        /// <summary>
        /// 券详细仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cvinfoAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>(); }
        }

        /// <summary>
        /// 券模板仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvRuleAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>(); }
        }

        /// <summary>
        /// 导出文件存放目录（临时目录）
        /// </summary>
        private static string TempPath = string.Empty;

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
        /// 导出
        /// </summary>
        /// <returns></returns>
        async Task IExportService.Export(UserExportTask item)
        {
            if (item.ExportTaskType != ExportTaskType.ThirdPartyVCode) { return; }

            //判断查询条件是否存在
            if (string.IsNullOrEmpty(item.QueryString))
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
            SaveAbsolutePath = AppDomain.CurrentDomain.BaseDirectory;
            TempPath = SaveRelativePath = "CouponExport/" + dt.Year + "/" + dt.Month + "/" + dt.Day + "/" + item.UID + "/ThirdPartyVCode/";


            #region 导出第三方券记录
            //压缩文件名称
            YaSuoFileName = Mc.Util.GUDIHelper.GetBy16();
            //获取存储目录的相对路径
            SaveRelativePath += "Release/" + YaSuoFileName + "/";
            //获取存储目录的绝对路径
            SaveAbsolutePath += SaveRelativePath;
            //获取导出文件临时存放路径
            TempPath = AppDomain.CurrentDomain.BaseDirectory + TempPath + YaSuoFileName + "/";
            //取得查询条件                        
            var filter = new BsonDocumentFilterDefinition<ThirdPartyVCode>(QueryDocument.Parse(item.QueryString));
            //通过查询条件取得数据的总数量
            long count = await thirdVCodera.CountAsync(filter: filter).ConfigureAwait(false);
            //判断是否存在数据
            if (count == 0)
            {
                item.Desc = "当前查询条件下无任何数据";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                item.Desc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            //取得获取数据的次数
            int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));

            string fileName = string.Empty;

            try
            {
                #region 循环获取并生成Excel

                for (int i = 0; i < PageSize; i++)
                {
                    //获取第三方券记录
                    List<ThirdPartyVCode> tpvcList = await thirdVCodera.GetListAsync(filter: filter, limit: ConfigHelper.SingleQueryCount, skip: i * ConfigHelper.SingleQueryCount, sort: ThirdPartyVCodeRepositoryAsync.Sort.Descending(nameof(Mc.CardVoucher.Entity.Util._id))).ConfigureAwait(false);
                    //判断是否存在第三方券记录
                    if (tpvcList == null || tpvcList.Count == 0)
                    {
                        item.Desc = "当前查询条件下无任何数据";
                        await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                        break;
                    }

                    var CVIIDList = tpvcList.Select(x => x.CardVoucherInfoID).ToList();
                    var cviList = new List<CardVoucherInfo>();
                    if (CVIIDList != null && CVIIDList.Count > 0)
                    {
                        cviList = await cvinfoAsync.GetByIDList(CVIIDList);
                    }
                    var CVRIDList = tpvcList.Select(x => x.CardVoucherRuleID).ToList();
                    var cvrList = new List<CardVoucherRule>();
                    if (CVRIDList != null && CVRIDList.Count > 0)
                    {
                        cvrList = await cvRuleAsync.GetListAsync(x => CVRIDList.Contains(x.ID));
                    }
                    //Excel文件名称
                    fileName = "第三方券列表 " + DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    //生成DataTable
                    var dataTable = ThirdVCodeDataTable(tpvcList, cviList, cvrList);
                    //导出Excel
                    Mc.CardVoucher.Entity.Util.ExportExcel(dataTable, TempPath, fileName);
                    fileName = string.Empty;
                }

                #endregion

                //将压缩文件上传到阿里云OSS
                string fileKey = ConfigHelper.UploadBaseKey + "/ThirdPartyVCode/" + item.UID;
                await ExportCore.GetInstance.UploadFile(fileKey, TempPath, SaveAbsolutePath, "第三方券列表", item);
            }
            catch (Exception ex)
            {
                item.Desc = "生成失败，异常原因：【" + ex.ToString() + "】";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
            }

            #endregion
        }

        #endregion

        #region 生成第三方券记录表DataTable

        /// <summary>
        /// 生成第三方券记录表DataTable
        /// </summary>
        /// <param name="tpvcList"></param>
        /// <param name="cviList"></param>
        /// <param name="cvrList"></param>
        /// <returns></returns>
        private DataTable ThirdVCodeDataTable(List<ThirdPartyVCode> tpvcList, List<CardVoucherInfo> cviList, List<CardVoucherRule> cvrList)
        {
            DataTable table = new DataTable();

            table.Columns.Add("券种类", typeof(string));
            table.Columns.Add("券模板编号", typeof(string));
            table.Columns.Add("券名称", typeof(string));
            table.Columns.Add("券码(验证码)", typeof(string));
            table.Columns.Add("领取状态", typeof(string));
            table.Columns.Add("使用状态", typeof(string));
            table.Columns.Add("导入时间", typeof(string));
            table.Columns.Add("状态", typeof(string));

            foreach (var item in tpvcList)
            {
                var cvi = new CardVoucherInfo();
                var cvr = new CardVoucherRule();
                if (item.CardVoucherInfoID > 0)
                {
                    cvi = cviList.Find(x => x.ID == item.CardVoucherInfoID);
                }
                else
                {
                    cvi = null;
                }
                if (item.CardVoucherRuleID > 0)
                {
                    cvr = cvrList.Find(x => x.ID == item.CardVoucherRuleID);
                }
                DataRow row = table.NewRow();
                row["券种类"] = item.Type.Description();
                row["券模板编号"] = cvr.RuleNo;
                row["券名称"] = cvr.Name;
                row["券码(验证码)"] = item.VCode;
                row["领取状态"] = cvi == null ? ReceiveState.NotReceive.Description() : cvi.ReceiveState.Description();
                row["使用状态"] = item.UseState.Description();
                row["导入时间"] = item.ImportTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["状态"] = item.State.Description();
                table.Rows.Add(row);
            }

            return table;
        }

        #endregion

    }
}
