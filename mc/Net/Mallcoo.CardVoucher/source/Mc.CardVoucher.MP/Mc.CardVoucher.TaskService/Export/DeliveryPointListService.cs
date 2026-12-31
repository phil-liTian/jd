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
    /// 主动发券数据导出任务
    /// </summary>
    public class DeliveryPointListService : IExportService
    {
        #region 初始化

        /// <summary>
        /// 投放点记录
        /// </summary>
        private DeliveryPointRepositoryAsync deliveryAsync
        {
            get { return RepositoryContainer.Resolve<DeliveryPointRepositoryAsync>(); }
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
            if (item.ExportTaskType != ExportTaskType.DeliveryPointList) { return; }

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
            TempPath = SaveRelativePath = "CouponExport/" + dt.Year + "/" + dt.Month + "/" + dt.Day + "/" + item.UID + "/DeliveryPoint/";


            //压缩文件名称
            YaSuoFileName = Mc.Util.GUDIHelper.GetBy16();
            //获取存储目录的相对路径
            SaveRelativePath += "Release/" + YaSuoFileName + "/";
            //获取存储目录的绝对路径
            SaveAbsolutePath += SaveRelativePath;
            //获取导出文件临时存放路径
            TempPath = AppDomain.CurrentDomain.BaseDirectory + TempPath + YaSuoFileName + "/";
            //取得查询条件                        
            var filter4 = new BsonDocumentFilterDefinition<DeliveryPoint>(QueryDocument.Parse(item.QueryString));
            //通过查询条件取得数据的总数量
            long count4 = await deliveryAsync.CountAsync(filter: filter4).ConfigureAwait(false);
            //判断是否存在数据
            if (count4 == 0)
            {
                item.Desc = "当前查询条件下无任何数据";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            //判断数据是否超过啦上限
            if (count4 > ConfigHelper.MaxExportCount)
            {
                item.Desc = "当前查询条件下得到的数据数量为：[" + count4 + "],已经超出导出数据最大值上限!";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            //取得获取数据的次数
            int PageSize4 = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count4) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));

            string fileName = string.Empty;

            try
            {
                #region 循环获取并生成Excel

                for (int i = 0; i < PageSize4; i++)
                {
                    //获取奖券记录
                    List<DeliveryPoint> deliveryList = await deliveryAsync.GetListAsync(filter: filter4, limit: ConfigHelper.SingleQueryCount, skip: i * ConfigHelper.SingleQueryCount, sort: DeliveryPointRepositoryAsync.Sort.Descending(nameof(DeliveryPoint.ID))).ConfigureAwait(false);
                    //判断是否存在奖券记录
                    if (deliveryList == null || deliveryList.Count == 0)
                    {
                        item.Desc = "当前查询条件下无任何数据";
                        await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                        break;
                    }

                    //Excel文件名称
                    fileName = "主动发券列表 " + DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    //生成DataTable
                    var dataTable = DeliveryPointDataTable(deliveryList);
                    //导出Excel
                    Mc.CardVoucher.Entity.Util.ExportExcel(dataTable, TempPath, fileName);
                    fileName = string.Empty;
                }

                #endregion

                //将压缩文件上传到阿里云OSS
                string fileKey = ConfigHelper.UploadBaseKey + "/DeliveryPoint/" + item.UID;
                await ExportCore.GetInstance.UploadFile(fileKey, TempPath, SaveAbsolutePath, "主动发券列表", item);
            }
            catch (Exception ex)
            {
                item.Desc = "生成失败，异常原因：【" + ex.ToString() + "】";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
            }
        }

        /// <summary>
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


        #endregion

    }
}
