using Mc.MemberPro.Business;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.Repository.OtherSys;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Service
{
    /// <summary>
    /// 兑换码导出service
    /// </summary>
    public class RedeemCodeDetailExportService
    {
        #region Init

        /// <summary>
        /// 付费会员基础配置
        /// </summary>
        private readonly MemberPlusConfigRepo memberPlusConfigRepo;

        /// <summary>
        /// 价格规格
        /// </summary>
        private readonly PriceSpecRepo priceSpecRepo;

        /// <summary>
        /// 卡级
        /// </summary>
        private readonly CardLevelRepo cardLevelRepo;

        /// <summary>
        /// 兑换码记录
        /// </summary>
        private readonly RedeemCodeRepo redeemCodeRepo;

        /// <summary>
        /// 兑换码明细
        /// </summary>
        private readonly RedeemCodeDetailRepo redeemCodeDetailRepo;
        /// <summary>
        /// 下载中心 导出任务表
        /// </summary>
        private readonly ExportExcelRepositoryAsync ExportExcelRep;

        private readonly ExportService exportService;

        public delegate void ActiveExport(long mallID, long userID, long redeemCodeID, int exportMaxCount);


        public RedeemCodeDetailExportService(MemberPlusConfigRepo memberPlusConfigRepo, PriceSpecRepo priceSpecRepo
            , CardLevelRepo cardLevelRepo, RedeemCodeRepo redeemCodeRepo, RedeemCodeDetailRepo redeemCodeDetailRepo
            , ExportExcelRepositoryAsync exportExcelRepositoryAsync, ExportService exportService)
        {
            this.memberPlusConfigRepo = memberPlusConfigRepo;
            this.priceSpecRepo = priceSpecRepo;
            this.cardLevelRepo = cardLevelRepo;
            this.redeemCodeRepo = redeemCodeRepo;
            this.redeemCodeDetailRepo = redeemCodeDetailRepo;
            this.ExportExcelRep = exportExcelRepositoryAsync;
            this.exportService = exportService;
        }

        #endregion

        #region 兑换码导出
        /// <summary>
        /// 兑换码导出
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="redeemCodeID"></param>
        /// <param name="exportMaxCount"></param>
        /// <returns></returns>
        public async Task RedeemCodeDetailExport(long mallID, long userID, long redeemCodeID, int exportMaxCount)
        {
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var exportExcel = await exportService.CreateExportTask(mallID, userID, Mall.Enum.ExportExcelType.VIP_RedeemCodeDetail);

            #region 获取需要导出的数量
            long count = await redeemCodeDetailRepo.GetExportCount(mallID, redeemCodeID);
            if (count <= 0)
            {
                //将导出任务置为失败
                await ExportExcelRep.ExportFail(exportExcel.ID, "暂无数据，无法导出Excel", Mall.Enum.ExportExcelType.VIP_RedeemCodeDetail);

            }
            #endregion

            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.Year + "/" + nowTime.Month + "/" + nowTime.Day + "/redeemCodeDetail/" + nowTime.ToString("HH_mm_ss_fff") + "/" + userID + "/";
            //文件名动态生成，
            string fileName = string.Empty;

            #region 按批次循环导出
            int batchCount = (int)count / exportMaxCount + 1;
            //开始导出
            try
            {
                RedeemCode redeemCode = await redeemCodeRepo.GetAsync(A => A.MallID == mallID && A.ID == redeemCodeID);

                MemberPlusConfig memberPlusConfig = await memberPlusConfigRepo.GetAsync(A => A.MallID == mallID);

                PriceSpec priceSpec = await priceSpecRepo.GetByID(mallID, redeemCode.SkuID);

                CardLevel cardLevel = await cardLevelRepo.GetByID(mallID, priceSpec.CardLevelID);

                for (int i = 1; i <= batchCount; i++)
                {
                    fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                    var list = await redeemCodeDetailRepo.GetExportList(mallID, redeemCodeID, i, exportMaxCount);
                    if (list == null || list.Count == 0) { continue; }

                    DataTable table = RedeemCodeDetailExcelCreate(list, cardLevel, priceSpec, redeemCode);

                    Mc.Web.Util.ExcelHelper.ExportExcel(table, tempFilePath, fileName);
                }

                //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                var downloadUrl = exportService.ZipAndUpload(userID, tempFilePath, "redeemCodeDetail", nowTime);

                //将导出任务置为成功
                await ExportExcelRep.ExportSuccess(exportExcel.ID, downloadUrl, Mall.Enum.ExportExcelType.VIP_RedeemCodeDetail);

                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
            }
            catch (Exception ex)
            {
                //将导出任务置为失败
                await ExportExcelRep.ExportFail(exportExcel.ID, ex.ToString(), Mall.Enum.ExportExcelType.VIP_RedeemCodeDetail);
            }
            #endregion
        }


        /// <summary>
        ///  将集合转化为对应格式的DataTable
        /// </summary>
        /// <param name="redeemCodeDetails"></param>
        /// <param name="memberPlusConfig"></param>
        /// <param name="redeemCode"></param>
        /// <returns></returns>
        private DataTable RedeemCodeDetailExcelCreate(List<RedeemCodeDetail> redeemCodeDetails, CardLevel cardLevel, PriceSpec priceSpec, RedeemCode redeemCode)
        {
            DataTable table = new DataTable();

            table.Columns.Add("投放编号", typeof(string));
            table.Columns.Add("标题", typeof(string));
            table.Columns.Add("发放人", typeof(string));
            table.Columns.Add("兑换码", typeof(string));
            table.Columns.Add("卡级名称", typeof(string));
            table.Columns.Add("规格名称", typeof(string));
            table.Columns.Add("时长", typeof(string));
            table.Columns.Add("状态", typeof(string));
            table.Columns.Add("兑换人会员卡号", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("兑换时间", typeof(string));
            table.Columns.Add("过期时间", typeof(string));
            table.Columns.Add("生成时间", typeof(string));

            foreach (var redeemCodeDetail in redeemCodeDetails)
            {
                DataRow row = table.NewRow();
                table.Rows.Add(row);

                row["投放编号"] = redeemCodeDetail.RedeemCodeID.ToString();
                row["标题"] = redeemCode.Title.ToString();
                row["发放人"] = redeemCode.Releaser;
                row["兑换码"] = redeemCodeDetail.RedeemCode;
                row["卡级名称"] = cardLevel.CardLevelName;
                row["规格名称"] = priceSpec.PriceSpecName;
                row["时长"] = MemberProConfigBusiness.GetInstance.GetValidDateDesc(priceSpec.IndateType, priceSpec.ValidDate, priceSpec.FixedDateBegin, priceSpec.FixedDateEnd);
                row["状态"] = redeemCodeDetail.RedeemCodeStatus.Description();
                row["兑换人会员卡号"] = redeemCodeDetail.CardNo;
                row["手机号"] = redeemCodeDetail.Mobile;
                row["兑换时间"] = redeemCodeDetail.RedeemTime.HasValue ? redeemCodeDetail.RedeemTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["过期时间"] = redeemCodeDetail.ExpireTime.HasValue ? redeemCodeDetail.ExpireTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["生成时间"] = redeemCodeDetail.EnableTime.HasValue ? redeemCodeDetail.EnableTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
            }

            return table;
        }
        #endregion
    }
}
