using Mc.CardVoucher.ContractModel.DTO.MP.Donation;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Service.Info;
using Mc.CardVoucher.TaskService.Core;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.Export
{
    /// <summary>
    /// 券转增导出Service
    /// </summary>
    public class CouponDonationExportService : IExportService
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
            if (item.ExportTaskType != ExportTaskType.CouponDonationList) { return; }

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
            TempPath = SaveRelativePath = "CouponExport/" + dt.Year + "/" + dt.Month + "/" + dt.Day + "/" + item.UID + "/CouponDonationList/";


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
            var donationParam = Newtonsoft.Json.JsonConvert.DeserializeObject<DonationPageListView>(item.QueryString);

            //导出数量
            long count = await CouponDonationService.GetInstance.GetPageListTotalCount(donationParam);
            //判断是否存在数据
            if (count == 0)
            {
                item.Desc = "当前查询条件下无任何数据";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            //记录导出总数量
            await ExportCore.GetInstance.RecordDataCount(item.ID, count);
            //判断数据是否超过啦上限
            if (count > ConfigHelper.MaxExportCount)
            {
                item.Desc = "当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            //是否展示券码
            bool vcodeShow = string.IsNullOrWhiteSpace(donationParam.VCode);

            //取得获取数据的次数
            int PageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));

            string fileName = string.Empty;

            var cmsUser = AuthCommon.GetInstance.GetCmsUserByID(item.UID);

            try
            {
                #region 循环获取并生成Excel

                for (int i = 0; i < PageSize; i++)
                {
                    //获得券投放渠道数据列表
                    donationParam.PageIndex = i + 1;
                    donationParam.PageSize = ConfigHelper.SingleQueryCount;
                    List<DonationPageListModel> donationList = await CouponDonationService.GetInstance.GetPageList(donationParam, cmsUser, 2).ConfigureAwait(false);
                    //判断是否存在第三方券记录
                    if (donationList == null || donationList.Count == 0)
                    {
                        if (donationParam.PageIndex == 1)
                        {
                            item.Desc = "当前查询条件下无任何数据";
                            await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                        }
                        break;
                    }

                    //Excel文件名称
                    fileName = "券转赠记录列表 " + DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    //生成DataTable
                    var dataTable = DonationDataTable(donationList, vcodeShow);
                    //导出Excel
                    Mc.CardVoucher.Entity.Util.ExportExcel(dataTable, TempPath, fileName);
                    fileName = string.Empty;
                }

                #endregion

                //将压缩文件上传到阿里云OSS
                string fileKey = ConfigHelper.UploadBaseKey + "/CouponDonationList/" + item.UID;
                await ExportCore.GetInstance.UploadFile(fileKey, TempPath, SaveAbsolutePath, "券转赠记录列表", item);
            }
            catch (Exception ex)
            {
                item.Desc = "生成失败，异常原因：【" + ex.ToString() + "】";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
            }

            #endregion
        }

        #endregion

        #region 生成转增记录表DataTable

        /// <summary>
        /// 生成转增记录表DataTable
        /// </summary>
        /// <param name="donationList">转赠数据Model集合</param>
        /// <param name="vcodeShow">是否展示券码</param>
        /// <returns></returns>
        private DataTable DonationDataTable(List<DonationPageListModel> donationList, bool vcodeShow)
        {
            DataTable table = new DataTable();

            table.Columns.Add("券渠道", typeof(string));
            table.Columns.Add("券属性", typeof(string));
            table.Columns.Add("券类型", typeof(string));
            table.Columns.Add("商场券模板编号", typeof(string));

            table.Columns.Add("券名称", typeof(string));
            table.Columns.Add("券码", typeof(string));

            table.Columns.Add("赠与人手机号", typeof(string));
            table.Columns.Add("赠与人UID", typeof(string));
            table.Columns.Add("赠与发起时间", typeof(string));
            table.Columns.Add("受赠人手机号", typeof(string));
            table.Columns.Add("受赠人UID", typeof(string));
            table.Columns.Add("受赠领取时间", typeof(string));
            table.Columns.Add("转赠状态", typeof(string));

            foreach (var item in donationList)
            {
                DataRow row = table.NewRow();
                row["券渠道"] = ((Mc.CouponCenter.Enum.PlatformType)item.PlatformType).Description();
                row["券属性"] = item.LevelType.Description();
                row["券类型"] = item.Type.Description();
                row["商场券模板编号"] = item.CVRNo;

                row["券名称"] = item.CVIName;
                row["券码"] = CouponBusiness.FormatMPVCode(item.VCode, item.UseState, vcodeShow);

                row["赠与人手机号"] = item.BestowMobile;
                row["赠与人UID"] = item.BestowUserID;
                row["赠与发起时间"] = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["受赠人手机号"] = item.AcceptMobile;
                row["受赠人UID"] = item.AcceptUserID;
                row["受赠领取时间"] = item.AcceptTime > DateTime.MinValue ? item.AcceptTime.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["转赠状态"] = item.DonationState.Description();
                table.Rows.Add(row);
            }

            return table;
        }

        #endregion
    }
}
