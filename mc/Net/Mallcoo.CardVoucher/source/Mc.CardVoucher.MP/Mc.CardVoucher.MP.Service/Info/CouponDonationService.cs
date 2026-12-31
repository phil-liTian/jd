using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.Donation;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.MPUserIdentity.ContractModel;
using Mc.Util;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Info
{
    /// <summary>
    /// 券转赠Service
    /// </summary>
    public class CouponDonationService
    {
        #region GetInstance
        private static Lazy<CouponDonationService> _lazy = new Lazy<CouponDonationService>(() => { return new CouponDonationService(); });
        public static CouponDonationService GetInstance => _lazy.Value;
        private CouponDonationService() { }
        #endregion

        #region Init
        /// <summary>
        /// 券转赠信息-异步仓储
        /// </summary>
        private CouponDonationInfoRepositoryAsync couponDonationRepAsync => RepositoryContainer.Resolve<CouponDonationInfoRepositoryAsync>();

        /// <summary>
        /// 券信息 - 异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync couponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        ///// <summary>
        ///// 券信息 - 异步仓储
        ///// </summary>
        //private CouponAffiliateRepositoryAsync couponAffiliateRepAsync => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync>();

        /// <summary>
        /// 券附属规则信息V2 - 异步仓储
        /// </summary>
        private CouponAffiliateV2RepositoryAsync couponAffiliateV2RepAsync => RepositoryContainer.Resolve<CouponAffiliateV2RepositoryAsync>();

        /// <summary>
        /// 任务服务
        /// </summary>
        private static UserExportTaskService uetService = new UserExportTaskService();
        #endregion

        #region 列表分页查询
        /// <summary>
        /// 列表分页查询
        /// </summary>
        /// <param name="param">查询入参对象</param>
        /// <returns></returns>
        public async Task<DonationPageListResponse> GetPage(DonationPageListView param, CMSUserSModel cmsUser)
        {
            DonationPageListResponse response = new DonationPageListResponse();

            if (param == null) { return response; }

            //查询参数处理
            param = await GetPageListParamConvert(param);

            //结果集处理
            response.Count = await couponDonationRepAsync.GetPageCount(param);
            response.DonationPageList = await GetPageList(param, cmsUser, 1);

            return response;
        }

        /// <summary>
        /// 获取列表分页集合
        /// </summary>
        /// <param name="param"></param>
        /// <param name="cmsUser">后台用户实体</param>
        /// <param name="getPageType">获取分页类型（1：列表查询，2：数据导出）</param>
        /// <returns></returns>
        public async Task<List<DonationPageListModel>> GetPageList(DonationPageListView param, CMSUserSModel cmsUser, int getPageType)
        {
            //获取对应转赠记录列表
            List<CouponDonationInfo> donationList = await couponDonationRepAsync.GetPageList(param);
            if (donationList.Count == 0) { return new List<DonationPageListModel>(); }

            //获取对应券信息集合
            List<long> couponIDs = donationList.Select(x => x.CVIID).ToList();
            List<CardVoucherInfo> couponList = await couponRepAsync.GetListByIDs(couponIDs);

            //获取对应券附属信息集合
            List<long> cav2IDs = couponList.Select(x => x.CAV2ID).Distinct().ToList();
            List<CouponAffiliateV2> affiliateList = await couponAffiliateV2RepAsync.GetRuleNoList(cav2IDs);

            return GetPageListResponseHandle(cmsUser, getPageType, donationList, couponList, affiliateList);
        }

        /// <summary>
        /// 获取列表数据总量
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<long> GetPageListTotalCount(DonationPageListView param)
        {
            return await couponDonationRepAsync.GetPageCount(param);
        }

        #region 列表分页查询方法的入参处理
        /// <summary>
        /// 列表分页查询方法的入参处理
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task<DonationPageListView> GetPageListParamConvert(DonationPageListView param)
        {
            if (param == null) { return param; }

            if (!string.IsNullOrWhiteSpace(param.VCode))
            {
                param.CouponID = await couponRepAsync.GetIDByVCode(param.VCode);
                if (param.CouponID == 0) { param.CouponID = -1; }
            }

            return param;
        }
        #endregion

        #region 列表分页查询方法的结果集处理
        /// <summary>
        /// 列表分页查询方法的结果集处理
        /// </summary>
        /// <param name="cmsUser">后台用户实体</param>
        /// <param name="getPageType">获取分页类型（1：列表查询，2：数据导出）</param>
        /// <param name="donationList">转赠记录集合</param>
        /// <param name="couponList">券集合</param>
        /// <param name="affiliateList">券附属信息集合</param>
        /// <returns></returns>
        private List<DonationPageListModel> GetPageListResponseHandle(CMSUserSModel cmsUser, int getPageType, List<CouponDonationInfo> donationList, List<CardVoucherInfo> couponList
            , List<CouponAffiliateV2> affiliateList)
        {
            List<DonationPageListModel> list = ModelConverter.ConvertObject<List<CouponDonationInfo>, List<DonationPageListModel>>(donationList);

            foreach (var item in list)
            {
                CardVoucherInfo coupon = couponList.FirstOrDefault(x => x.ID == item.CVIID);
                CouponAffiliateV2 affiliate = null;

                if (coupon != null)
                {
                    item.VCode = coupon.VCode;
                    item.CVIName = coupon.Name;
                    item.UseState = coupon.UseState;
                    //获取对应附属信息
                    affiliateList.FirstOrDefault(x => x.ID == coupon.CAV2ID);
                }
                if (affiliate != null)
                {
                    item.CVRNo = affiliate.CouponCenterRuleNo;
                }

                #region 敏感数据处理
                DataPermissionType dataPermissionType = getPageType == 1 ? DataPermissionType.Query : DataPermissionType.Export;
                item.BestowMobile = PrivacyDataBusiness.ReplaceMobile(cmsUser, item.BestowMobile, dataPermissionType);
                item.AcceptMobile = PrivacyDataBusiness.ReplaceMobile(cmsUser, item.AcceptMobile, dataPermissionType);
                #endregion
            }

            return list;
        }
        #endregion

        #endregion

        #region 列表导出Excel
        /// <summary>
        /// 提交导出请求
        /// </summary>
        /// <param name="param">请求入参</param>
        /// <param name="currentUserID">操作人ID</param>
        /// <param name="search_minute">导出间隔时间（分钟）</param>
        /// <returns></returns>
        public async Task<Result> RequestExport(DonationPageListView param, int search_minute, long currentUserID)
        {
            if (currentUserID <= 0)
            {
                return new Result() { Code = Code.ParameterError, Message = "查询条件错误" };
            }

            //查询参数处理
            param = await GetPageListParamConvert(param);
            param.PageIndex = 1;
            param.PageSize = 1;

            #region 查询条件是否在限定时间内再次查询
            string queryString = Newtonsoft.Json.JsonConvert.SerializeObject(param);
            bool flag = await uetService.GetByTimeSlot(currentUserID, queryString, search_minute, Enum.ExportTaskType.CouponDonationList);
            if (flag)
            {
                return new Result() { Code = Code.Success, Message = search_minute + "分钟内已下载过" };
            }

            UserExportTask entity = new UserExportTask();
            entity.QueryString = queryString;
            entity.MallID = param.MallID;
            entity.GroupID = 0;
            entity.UID = currentUserID;
            entity.ExportTaskType = ExportTaskType.CouponDonationList;
            entity.Status = ExportTaskStatus.Queue;
            //插入数据
            await uetService.TaskInsert(entity);
            return new Result() { Code = Code.Success, Message = "请等待一段时间后去下载页面下载" };
            #endregion
        }
        #endregion
    }
}
