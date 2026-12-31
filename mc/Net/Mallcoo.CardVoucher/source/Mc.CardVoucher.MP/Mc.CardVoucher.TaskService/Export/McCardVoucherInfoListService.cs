using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Service.Info;
using Mc.CardVoucher.TaskService.Core;
using Mc.CardVoucher.TaskService.Email;
using Mc.Mall.Entity.PageBuild;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Repository;
using Nest;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 猫管家核销明细导出
    /// </summary>
    public class McCardVoucherInfoListService : IExportService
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

        async Task IExportService.Export(UserExportTask item)
        {
            if (item.ExportTaskType != ExportTaskType.McCardVoucherInfoList) { return; }
            //判断查询条件是否存在
            if (string.IsNullOrEmpty(item.QueryString))
            {
                item.Desc = "未检测到查询条件";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            //检查此任务是否已经执行过
            if (await ExportCore.GetInstance.CheckExportIn(item.ID)) { return; }

            //把当前任务状态改为导出中
            await ExportCore.GetInstance.ExportIn(item).ConfigureAwait(false);

            DateTime dt = DateTime.Now;
            SaveAbsolutePath = AppDomain.CurrentDomain.BaseDirectory;
            TempPath = SaveRelativePath = "CouponExport/" + dt.Year + "/" + dt.Month + "/" + dt.Day + "/" + item.UID + "/CardVoucherInfo/";
            //压缩文件名称
            YaSuoFileName = Mc.Util.GUDIHelper.GetBy16();
            //获取存储目录的相对路径
            SaveRelativePath += "Release/" + YaSuoFileName + "/";
            //获取存储目录的绝对路径
            SaveAbsolutePath += SaveRelativePath;
            //获取导出文件临时存放路径
            TempPath = AppDomain.CurrentDomain.BaseDirectory + TempPath + YaSuoFileName + "/";
            //通过查询条件取得数据的总数量
            var param = JsonConvert.DeserializeObject<UseDetailExportParam>(item.QueryString);
            //获取核销方
            param.Verification = GetVeriType(param);
            long count1 = await CouponDbSwitchService.GetInstance.GetUseDetailListTotalCount(param);

            //判断数据是否超过50w上限
            if (count1 > 500000)
            {
                string content = $"尊敬的客户您好，您申请导出{param.OperatorTimeBegin?.ToString("yyyy-MM-dd")}至{param.OperatorTimeEnd?.ToString("yyyy-MM-dd")} 券核销明细记录，数据导出过多，超过导出数量上限（50w条），建议缩短时间后重试导出。";
                await SendEmail(item, content).ConfigureAwait(false);
                item.Desc = "当前查询条件下得到的数据数量为：[" + count1 + "],已经超出导出数据最大值上限!";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }

            //取得获取数据的次数
            int maxPageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count1) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));

            //是否集团层（有MallID：表示不是集团层）
            bool isGroup = item.MallID > 0 ? false : true;
            if (maxPageSize == 0) { maxPageSize = 1; }
            try
            {
                long? searchAfterID = null;
                for (int i = 1; i <= maxPageSize; i++)
                {
                    await OneExport(param, i);
                }
                //将压缩文件上传到阿里云OSS pulic 可以公网使用
                string fileKey = ConfigHelper.UploadBaseKey + "/McCardVoucherInfo/" + item.UID;
                await ExportCore.GetInstance.UploadFile(fileKey, TempPath, SaveAbsolutePath, "猫管家核销明细", item);
                var content = $"尊敬的客户您好，您申请导出{param.OperatorTimeBegin?.ToString("yyyy-MM-dd")}至{param.OperatorTimeEnd?.ToString("yyyy-MM-dd")} 券核销明细记录，附件为相关券核销明细数据，请注意查收。";
                content += $"<br/><br/>点击链接即可下载：<a href='{ConfigHelper.Coupon_MP_Url}Download/{item.UniqueID}' target='_blank'>{param.OperatorTimeBegin?.ToString("yyyy-MM-dd")}至{param.OperatorTimeEnd?.ToString("yyyy-MM-dd")} 券核销明细</a>";

                await SendEmail(item, content).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                item.Desc = "生成失败，异常原因：【" + ex.ToString() + "】";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
            }
        }

        /// <summary>
        /// 获取核销方
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private VerificationType GetVeriType(UseDetailExportParam request)
        {
            VerificationType veriType = VerificationType.MallVerification;
            if (request.ShopID > 0)
            {
                veriType = VerificationType.ShopVerification;
            }
            return veriType;
        }

        /// <summary>
        /// 推送邮件
        /// </summary>
        /// <param name="item"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        private static async Task SendEmail(UserExportTask item, string content)
        {
            if (string.IsNullOrWhiteSpace(item.Email)) { return; }
            var res = await SendEmailService.GetInstance.Send(new Email.request.SendEmailRequest
            {
                isHtml = 1,
                senderId = long.Parse(ConfigHelper.EMailAccount),
                title = "券核销明细记录导出",
                to = item.Email,
                content = content
            });
            if (res.Code != Code.Success)
            {
                item.Desc = $"发送邮件失败：{res.Message}";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
            }
        }

        /// <summary>
        /// 单个excel文件导出
        /// </summary>
        /// <param name="param"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        private async Task OneExport(UseDetailExportParam param, int pageIndex)
        {
            List<CardVoucherInfo> couponList = await CouponDbSwitchService.GetInstance.GetUseDetailList(param, pageIndex, ConfigHelper.SingleQueryCount);

            //Excel文件名称
            string fileName = "猫管家核销明细 " + DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + pageIndex + "].xls";
            //生成DataTable
            var dataTable = DataTableBusiness.CouponToDataTableForMc(couponList);
            //导出Excel
            Mc.CardVoucher.Entity.Util.ExportExcel(dataTable, TempPath, fileName);
        }
    }
}
