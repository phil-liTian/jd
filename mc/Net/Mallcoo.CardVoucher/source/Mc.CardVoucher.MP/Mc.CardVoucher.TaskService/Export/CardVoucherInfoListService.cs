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
using Mc.CardVoucher.MP.Repository.Basic;
using Mc.CardVoucher.MP.Service;
using MongoDB.Repository;
using System.IO;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.TaskService.Core;
using Mc.CardVoucher.MP.Repository.Info;
using Mc.MPUserIdentity.ContractModel;
using Mc.CardVoucher.MP.Service.Info;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 券详细导出任务
    /// </summary>
    public class CardVoucherInfoListService : IExportService
    {
        #region 初始化
        /// <summary>
        /// 券详细es仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync_ES couponRepAsync_ES => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync_ES>();

        /// <summary>
        /// 券详细仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync_Hidden cvinfoAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync_Hidden>(); }
        }

        /// <summary>
        /// 投放渠道仓储
        /// </summary>
        private PutInChannelRepositoryAsync channelAsync
        {
            get { return RepositoryContainer.Resolve<PutInChannelRepositoryAsync>(); }
        }

        ///// <summary>
        ///// 券中心 - 券附属模板表 异步仓储
        ///// </summary>
        //private CouponAffiliateRepositoryAsync_Hidden ccCouponAffiliateRepAsync => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync_Hidden>();

        /// <summary>
        /// 券中心 - 券附属规则表V2 异步仓储 隐藏节点
        /// </summary>
        private CouponAffiliateV2RepositoryAsync_Hidden ccCouponAffiliateV2RepAsync_Hidden => RepositoryContainer.Resolve<CouponAffiliateV2RepositoryAsync_Hidden>();

        /// <summary>
        /// 券中心 - 券核销版本表 异步仓储
        /// </summary>
        private VerificationRuleRepositoryAsync vrRepAsync => RepositoryContainer.Resolve<VerificationRuleRepositoryAsync>();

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
            if (item.ExportTaskType != ExportTaskType.CardVoucherInfoList) { return; }

            //判断查询条件是否存在
            if (string.IsNullOrEmpty(item.QueryString))
            {
                item.Desc = "未检测到查询条件";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }

            //检查此任务是否已经执行过
            if (await ExportCore.GetInstance.CheckExportIn(item.ID)) { return; }

            #region 判断当前导出用户是否有 导出敏感数据 的权限
            Tuple<bool, string> sdeCheckTup = AuthCommon.GetInstance.SensitiveDataExportCheck(item.UID);
            if (!string.IsNullOrEmpty(sdeCheckTup.Item2))
            {
                item.Desc = sdeCheckTup.Item2;
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            #endregion

            //把当前任务状态改为导出中
            await ExportCore.GetInstance.ExportIn(item).ConfigureAwait(false);

            DateTime dt = DateTime.Now;
            SaveAbsolutePath = AppDomain.CurrentDomain.BaseDirectory;
            TempPath = SaveRelativePath = "CouponExport/" + dt.Year + "/" + dt.Month + "/" + dt.Day + "/" + item.UID + "/CardVoucherInfo/";

            #region 券详细导出
            //压缩文件名称
            YaSuoFileName = Mc.Util.GUDIHelper.GetBy16();
            //获取存储目录的相对路径
            SaveRelativePath += "Release/" + YaSuoFileName + "/";
            //获取存储目录的绝对路径
            SaveAbsolutePath += SaveRelativePath;
            //获取导出文件临时存放路径
            TempPath = AppDomain.CurrentDomain.BaseDirectory + TempPath + YaSuoFileName + "/";
            //通过查询条件取得数据的总数量
            //long count1 = await couponRepAsync_ES.GetExportCount(item.QueryString);
            long count1 = await CouponDbSwitchService.GetInstance.GetExportCount(item.QueryString);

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
            int maxPageSize = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count1) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));

            //是否集团层（有MallID：表示不是集团层）
            bool isGroup = item.MallID > 0 ? false : true;

            var cmsUser = AuthCommon.GetInstance.GetCmsUserByID(item.UID);

            try
            {
                #region 循环获取并生成Excel
                long? searchAfterID = null;
                for (int i = 0; i < maxPageSize; i++)
                {
                    searchAfterID = await OneExport(sdeCheckTup.Item1, cmsUser, item, searchAfterID, i, isGroup);
                }

                #endregion

                //将压缩文件上传到阿里云OSS
                string fileKey = ConfigHelper.UploadBaseKey + "/CardVoucherInfo/" + item.UID;
                await ExportCore.GetInstance.UploadFile(fileKey, TempPath, SaveAbsolutePath, "券明细列表", item);
            }
            catch (Exception ex)
            {
                item.Desc = "生成失败，异常原因：【" + ex.ToString() + "】";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
            }

            #endregion
        }

        /// <summary>
        /// 单个excel文件导出
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <param name="item"></param>
        /// <param name="searchAfterID"></param>
        /// <param name="i"></param>
        /// <param name="isGroup"></param>
        /// <returns></returns>
        private async Task<long?> OneExport(bool haveSensitiveDataExport, CMSUserSModel cmsUser, UserExportTask item, long? searchAfterID, int i, bool isGroup)
        {
            //获取奖券记录
            //var tup_CouponList = await couponRepAsync_ES.GetExportList(item.QueryString, ConfigHelper.SingleQueryCount, searchAfterID);
            //List<CardVoucherInfo> couponList = tup_CouponList.Item1;
            List<CardVoucherInfo> couponList = await CouponDbSwitchService.GetInstance.GetExportList(item.QueryString, ConfigHelper.SingleQueryCount, searchAfterID);
            //判断是否存在奖券记录
            if (couponList == null || couponList.Count == 0)
            {
                item.Desc = "当前查询条件下无任何数据";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return null;
            }

            List<long> cav2IDList = couponList.Select(x => x.CAV2ID).Distinct().ToList();
            //List<CouponAffiliate> cardRuleList = await ccCouponAffiliateRepAsync.GetExportList(couponIDList);
            List<CouponAffiliateV2> cardRuleList = await ccCouponAffiliateV2RepAsync_Hidden.GetExportList(cav2IDList);
            var channelIDList = couponList.Select(x => x.PutInChannelID).Distinct().ToList();//渠道编号 需创建索引
            var channelList = await channelAsync.GetListAsync(x => channelIDList.Contains(x.ID));
            List<UseChannel> useChannelList = await UseChannelService.GetInstance.GetAll();
            List<long> vrIDList = couponList.Select(x => x.VerifiRuleVersionID).Distinct().ToList();
            List<VerificationRule> vrList = await vrRepAsync.GetJoinMallListByIDs(vrIDList);

            //Excel文件名称
            string fileName = "券明细列表 " + DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
            //生成DataTable
            var dataTable = DataTableBusiness.CouponToDataTable(isGroup, haveSensitiveDataExport, cmsUser, couponList, cardRuleList, channelList, useChannelList, vrList);
            //导出Excel
            Mc.CardVoucher.Entity.Util.ExportExcel(dataTable, TempPath, fileName);

            return couponList.Min(x => x.ID);
        }

        #endregion

    }
}
