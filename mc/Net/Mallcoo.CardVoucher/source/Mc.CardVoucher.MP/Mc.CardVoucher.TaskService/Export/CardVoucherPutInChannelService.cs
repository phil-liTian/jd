using Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Service;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.Export
{
    public class CardVoucherPutInChannelService : IExportService
    {
        #region 初始化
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
            if (item.ExportTaskType != ExportTaskType.PutInChannelList) { return; }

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
            TempPath = SaveRelativePath = "CouponExport/" + dt.Year + "/" + dt.Month + "/" + dt.Day + "/" + item.UID + "/PutInChannelList/";


            #region 导出投放记录
            //压缩文件名称
            YaSuoFileName = Mc.Util.GUDIHelper.GetBy16();
            //获取存储目录的相对路径
            SaveRelativePath += "Release/" + YaSuoFileName + "/";
            //获取存储目录的绝对路径
            SaveAbsolutePath += SaveRelativePath;
            //获取导出文件临时存放路径
            TempPath = AppDomain.CurrentDomain.BaseDirectory + TempPath + YaSuoFileName + "/";
            //取得查询条件                        
            var putinCM = Newtonsoft.Json.JsonConvert.DeserializeObject<PutInCouponManageParam>(item.QueryString);

            PutInCouponManageService picmService = new PutInCouponManageService();

            //导出数量
            long count = await picmService.GetPageTotalCount(putinCM);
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

            //是否集团层（有MallID：表示不是集团层）
            bool isGroup = item.MallID > 0 ? false : true;

            try
            {
                #region 循环获取并生成Excel

                for (int i = 0; i < PageSize; i++)
                {
                    //获得券投放渠道数据列表
                    putinCM.PageIndex = i + 1;
                    putinCM.PageSize = ConfigHelper.SingleQueryCount;
                    List<PutInCouponManageModel> picmList = (await picmService.GetPageList(putinCM).ConfigureAwait(false)).Data;
                    //判断是否存在第三方券记录
                    if (picmList == null || picmList.Count == 0)
                    {
                        if (putinCM.PageIndex == 1)
                        {
                            item.Desc = "当前查询条件下无任何数据";
                            await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                        }
                        break;
                    }

                    //Excel文件名称
                    fileName = "券库存投放渠道列表 " + DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    //生成DataTable
                    var dataTable = PICMDataTable(isGroup, picmList);
                    //导出Excel
                    Mc.CardVoucher.Entity.Util.ExportExcel(dataTable, TempPath, fileName);
                    fileName = string.Empty;
                }

                #endregion

                //将压缩文件上传到阿里云OSS
                string fileKey = ConfigHelper.UploadBaseKey + "/PutInChannelList/" + item.UID;
                await ExportCore.GetInstance.UploadFile(fileKey, TempPath, SaveAbsolutePath, "券库存投放渠道列表", item);
            }
            catch (Exception ex)
            {
                item.Desc = "生成失败，异常原因：【" + ex.ToString() + "】";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
            }

            #endregion
        }

        #endregion

        #region 生成投放记录表DataTable

        /// <summary>
        /// 生成投放记录表DataTable
        /// </summary>
        /// <param name="isGroup">是否集团层</param>
        /// <param name="putInList">投放数据Model集合</param>
        /// <returns></returns>
        private DataTable PICMDataTable(bool isGroup, List<PutInCouponManageModel> putInList)
        {
            DataTable table = new DataTable();

            table.Columns.Add("编号", typeof(string));
            if (!isGroup)
            {
                table.Columns.Add("券渠道", typeof(string));
                table.Columns.Add("券属性", typeof(string));
            }
            table.Columns.Add("集团券模板编号", typeof(string));
            table.Columns.Add("商场券模板编号", typeof(string));
            table.Columns.Add("商户券模板编号", typeof(string));

            table.Columns.Add("券类型", typeof(string));
            table.Columns.Add("券名称", typeof(string));
            table.Columns.Add("有效期", typeof(string));
            if (isGroup)
            {
                table.Columns.Add("券投放主体类型", typeof(string));
                table.Columns.Add("券投放商场", typeof(string));
            }
            table.Columns.Add("投放渠道", typeof(string));
            table.Columns.Add("一级渠道ID", typeof(string));
            table.Columns.Add("一级渠道名称", typeof(string));
            table.Columns.Add("总库存", typeof(string));
            table.Columns.Add("可用库存", typeof(string));
            table.Columns.Add("渠道库存", typeof(string));
            table.Columns.Add("渠道可用库存", typeof(string));
            table.Columns.Add("最后修改", typeof(string));

            foreach (var item in putInList)
            {
                DataRow row = table.NewRow();
                row["编号"] = item.ID;
                if (!isGroup)
                {
                    row["券渠道"] = item.PlatformTypeDesc;
                    row["券属性"] = item.LevelTypeDesc;
                }
                row["集团券模板编号"] = item.GroupRuleNo;
                row["商场券模板编号"] = item.RuleNo;
                row["商户券模板编号"] = item.ShopRuleNo;
                row["券类型"] = item.CardVoucherTypeName;
                row["券名称"] = item.RuleName;
                row["有效期"] = item.UseSpanDsc;
                if (isGroup)
                {
                    row["券投放主体类型"] = item.PutInLevelTypeDesc;
                    row["券投放商场"] = item.MallName;
                }
                row["投放渠道"] = item.PutInChannelName;
                row["一级渠道ID"] = item.ThirdPartyID;
                row["一级渠道名称"] = item.ThirdPartyName;
                row["总库存"] = item.StoreCount;
                row["可用库存"] = item.StoreOverCount;
                row["渠道库存"] = item.ChannelStoreCount;
                row["渠道可用库存"] = item.ChannelStoreOverCount;
                row["最后修改"] = item.UserModifiedDesc;
                table.Rows.Add(row);
            }

            return table;
        }

        #endregion
    }
}
