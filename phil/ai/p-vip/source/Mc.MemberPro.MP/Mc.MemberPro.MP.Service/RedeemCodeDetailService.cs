using Mc.MemberPro.Business;
using Mc.MemberPro.Code;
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
    /// 兑换码明细service
    /// </summary>
    public class RedeemCodeDetailService
    {

        #region Init
        private readonly RedeemCodeDetailRepo redeemCodeDetailRepo;

        private readonly RedeemCodeRepo redeemCodeRepo;

        private readonly PriceSpecRepo priceSpecRepo;

        private readonly CardLevelRepo cardLevelRepo;

        /// <summary>
        /// 下载中心 导出任务表
        /// </summary>
        private readonly ExportExcelRepositoryAsync ExportExcelRep;

        private readonly ExportService exportService;

        private readonly ConfigService configService;

        private readonly UserService userService;

        public RedeemCodeDetailService(RedeemCodeDetailRepo redeemCodeDetailRepo, RedeemCodeRepo redeemCodeRepo
            , PriceSpecRepo priceSpecRepo, CardLevelRepo cardLevelRepo, ExportExcelRepositoryAsync exportExcelRepositoryAsync
            , ExportService exportService, ConfigService configService, UserService userService)
        {
            this.redeemCodeDetailRepo = redeemCodeDetailRepo;
            this.redeemCodeRepo = redeemCodeRepo;
            this.priceSpecRepo = priceSpecRepo;
            this.cardLevelRepo = cardLevelRepo;
            this.ExportExcelRep = exportExcelRepositoryAsync;
            this.exportService = exportService;
            this.configService = configService;
            this.userService = userService;
        }
        #endregion


        #region 兑换码明细列表导出excel
        /// <summary>
        /// 兑换码明细列表导出excel
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="keyword"></param>
        /// <param name="redeemCodeStatu"></param>
        /// <param name="redeemCodeID"></param>
        /// <param name="startexpireTime"></param>
        /// <param name="endexpireTime"></param>
        /// <param name="startenableTime"></param>
        /// <param name="endenableTime"></param>
        /// <param name="startredeemTime"></param>
        /// <param name="endredeemTime"></param>
        /// <param name="exportMaxCount"></param>
        /// <returns></returns>
        public async Task<ResponseModel> Export(long mallID, MPUserIdentity.ContractModel.CMSUserSModel cmsUser, long operateUserID, long userID, RedeemCodeStatus? redeemCodeStatu, long? redeemCodeID,
            DateTime? startexpireTime, DateTime? endexpireTime,
            DateTime? startenableTime, DateTime? endenableTime,
            DateTime? startredeemTime, DateTime? endredeemTime,
            List<long> skuIDList, string redeemCode, long autoSkuID
            , int exportMaxCount)
        {
            ResponseModel response = new ResponseModel();

            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var exportExcel = await exportService.CreateExportTask(mallID, operateUserID, Mall.Enum.ExportExcelType.VIP_RedeemCodeDetailList);

            #region 获取需要导出的数量
            long count = await redeemCodeDetailRepo.GetCount(mallID, userID, redeemCodeStatu, redeemCodeID, startexpireTime, endexpireTime, startenableTime, endenableTime, startredeemTime, endredeemTime, skuIDList, redeemCode, autoSkuID);
            if (count <= 0)
            {
                response.Code = (int)Mc.MemberPro.Code.CodeEnum.Fail;
                response.Message = "暂无数据，无法导出Excel";

                //将导出任务置为失败
                await ExportExcelRep.ExportFail(exportExcel.ID, response.Message, Mall.Enum.ExportExcelType.VIP_RedeemCodeDetailList);

                return response;
            }
            #endregion

            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.Year + "/" + nowTime.Month + "/" + nowTime.Day + "/redeemcodedetail/" + nowTime.ToString("HH_mm_ss_fff") + "/" + userID + "/";
            //文件名动态生成，
            string fileName = string.Empty;

            #region 按批次循环导出
            int batchCount = (int)count / exportMaxCount + 1;
            //开始导出
            try
            {
                bool isRefundAudit = await configService.IsRefundAudit(mallID);
                for (int i = 1; i <= batchCount; i++)
                {
                    fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                    var list = await redeemCodeDetailRepo.GetList(mallID, userID, redeemCodeStatu, redeemCodeID, startexpireTime, endexpireTime, startenableTime, endenableTime, startredeemTime, endredeemTime, skuIDList, redeemCode, autoSkuID, i, exportMaxCount);
                    if (list == null || list.Count() == 0) { continue; }
                    await userService.RedeemCodeDetailUserInfo(mallID, list);

                    List<long> skuIDs = list.Select(x => x.SkuID).Distinct().ToList();
                    var priceSpecList = await priceSpecRepo.GetByIDs(mallID, skuIDs);

                    List<long> cardLevelID = priceSpecList.Select(x => x.CardLevelID).Distinct().ToList();
                    var cardLevelList = await cardLevelRepo.GetByIDs(mallID, cardLevelID);

                    List<long> rcIDs = list.Select(x => x.RedeemCodeID).Distinct().ToList();
                    var rcList = await redeemCodeRepo.GetListAsync(A => rcIDs.Contains(A.ID));

                    DataTable table = RedeemCodeDetailExcelCreate(mallID, cmsUser, list, priceSpecList, cardLevelList, rcList);
                    Mc.Web.Util.ExcelHelper.ExportExcel(table, tempFilePath, fileName);
                }

                //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                var downloadUrl = exportService.ZipAndUpload(userID, tempFilePath, "redeemcodedetail", nowTime);

                //将导出任务置为成功
                await ExportExcelRep.ExportSuccess(exportExcel.ID, downloadUrl, Mall.Enum.ExportExcelType.VIP_RedeemCodeDetailList);

                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
            }
            catch (Exception ex)
            {
                //将导出任务置为失败
                await ExportExcelRep.ExportFail(exportExcel.ID, ex.ToString(), Mall.Enum.ExportExcelType.VIP_RedeemCodeDetailList);

                response.Code = (int)Mc.MemberPro.Code.CodeEnum.Fail;
                response.Message = ex.Message;
                return response;
            }
            #endregion

            response.Message = "文件导出中，请至下载中心查看";
            return response;
        }


        /// <summary>
        /// 将集合转化为对应格式的DataTable
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="list"></param>
        /// <param name="priceSpecList"></param>
        /// <param name="cardLevelList"></param>
        /// <param name="rcList"></param>
        /// <returns></returns>
        private DataTable RedeemCodeDetailExcelCreate(long mallID, MPUserIdentity.ContractModel.CMSUserSModel cmsUser, List<RedeemCodeDetail> list, List<PriceSpec> priceSpecList, List<CardLevel> cardLevelList, List<RedeemCode> rcList)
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

            foreach (var item in list)
            {
                var priceSpecName = "—";
                var cardLevelName = "—";
                var aPriceSpec = priceSpecList.Where(A => A.ID == item.SkuID).FirstOrDefault();
                if (aPriceSpec != null)
                {
                    priceSpecName = aPriceSpec.PriceSpecName;

                    //卡级名称
                    var cardLevel = cardLevelList.Where(A => A.ID == aPriceSpec.CardLevelID).FirstOrDefault();
                    cardLevelName = cardLevel != null ? cardLevel.CardLevelName : "—";
                }

                var cardNo = item.CardNo != null ? item.CardNo : "—";
                var mobile = item.Mobile != null ? item.Mobile : "—";
                var redeemTime = (item.RedeemTime != null) ? item.RedeemTime?.ToString("yyyy-MM-dd HH:mm:ss") : "—";

                DataRow row = table.NewRow();
                table.Rows.Add(row);

                row["投放编号"] = item.RedeemCodeID;
                row["标题"] = rcList.Where(A => A.ID == item.RedeemCodeID).FirstOrDefault().Title;
                row["发放人"] = rcList.Where(A => A.ID == item.RedeemCodeID).FirstOrDefault().Releaser;
                row["兑换码"] = item.RedeemCode;
                row["卡级名称"] = cardLevelName;
                row["规格名称"] = priceSpecName;
                row["时长"] = MemberProConfigBusiness.GetInstance.GetValidDateDesc(aPriceSpec.IndateType, aPriceSpec.ValidDate, aPriceSpec.FixedDateBegin, aPriceSpec.FixedDateEnd);
                row["状态"] = item.RedeemCodeStatus.GetDesc();
                row["兑换人会员卡号"] = cardNo;
                row["手机号"] = PrivacyDataBusiness.ReplaceMobile(cmsUser, mobile, DataPermissionType.Export);
                row["兑换时间"] = redeemTime;
                row["过期时间"] = item.ExpireTime?.ToString("yyyy-MM-dd HH:mm:ss");
                row["生成时间"] = item.EnableTime?.ToString("yyyy-MM-dd HH:mm:ss");
            }

            return table;
        }
        #endregion
    }
}
