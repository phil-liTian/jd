using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.ContractModel.DTO.MP.MPVerification;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Service.DICT;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    public class CouponVerfService
    {
        ///// <summary>
        ///// 卡券模板信息-异步仓储
        ///// </summary>
        //private CardVoucherRuleRepositoryAsync cvrRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 卡券信息-异步仓储
        ///// </summary>
        //private CardVoucherInfoRepositoryAsync cviRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>(); }
        //}
        /// <summary>
        /// 卡券信息-异步仓储-es
        /// </summary>
        private CardVoucherInfoRepositoryAsync_ES cviRepAsync_ES
        {
            get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync_ES>(); }
        }

        /// <summary>
        /// 券附属规则信息 - 异步仓储
        /// </summary>
        private CouponAffiliateRepositoryAsync couponAffiliateRepAsync => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync>();

        /// <summary>
        /// 后台分页查询[券核销集合]
        /// </summary>
        /// <param name="entity">券核销分页实体</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <returns></returns>
        public async Task<MPResponse<List<CouponVerfPageListViewModel>>> GetByCouponVerfPageList(VoucherDetailsListView param, CMSUserSModel cmsUser)
        {
            param.OperatorTimeEnd = param.OperatorTimeEnd != null ? param.OperatorTimeEnd.Value.AddHours(23).AddMinutes(59).AddSeconds(59) : param.OperatorTimeEnd;

            Tuple<List<CardVoucherInfo>, long> data = await cviRepAsync_ES.GetMPVerificationPageList(param);
            //因为数据量太大，切换到mongodb根本查不出来，所以没必要
            ////从web.config中读取配置，在 es 和 mongodb 中自如切换
            //bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["OpenEs"]);
            //if (openEs)
            //{
            //    data = await cviRepAsync_ES.GetMPVerificationPageList(param.MallID, param.Mobile, param.Name, param.NickName, param.OperatorTimeBegin, param.OperatorTimeEnd, param.RuleID, param.Type, param.PageSize, param.PageIndex);
            //}
            //else
            //{
            //    data = await cviRepAsync.GetMPVerificationPageList(param.MallID, param.Mobile, param.Name, param.NickName, param.OperatorTimeBegin, param.OperatorTimeEnd, cvrID, param.Type, param.PageSize, param.PageIndex);
            //}

            #region 获取其对应的券附属信息
            List<CouponAffiliate> affiliateList = null;
            if (data.Item2 > 0)
            {
                IEnumerable<long> couponIDs = data.Item1.Select(x => x.ID);
                affiliateList = await couponAffiliateRepAsync.GetListAsync(x => couponIDs.Contains(x.CouponID), p => new { p.CouponID, p.CouponCenterRuleNo, p.GroupRuleNo });
            }
            if (affiliateList == null) { affiliateList = new List<CouponAffiliate>(); }
            #endregion

            var mpverlst = new List<CouponVerfPageListViewModel>();
            foreach (var item in data.Item1)
            {
                var ruleEntity = affiliateList.FirstOrDefault(x => x.CouponID == item.ID);
                var cvplModel = new CouponVerfPageListViewModel()
                {
                    MallID = param.MallID,
                    GroupID = item.GroupID,
                    ID = item.ID,
                    CVRID = item.CardVoucherRuleID,
                    Name = item.Name,
                    OperatorTime = (item.OperatorTime == DateTime.MinValue ? "" : item.OperatorTime.ToString("yyyy-MM-dd HH:mm:ss")),
                    OperatorName = item.OperatorName,
                    VCode = item.VCode,
                    OperatorObjName = (item.Verification == VerificationType.MallVerification ? item.OperatorMallName : (item.Verification == VerificationType.ShopVerification ? item.OperatorShopName : "")),
                    Type = (int)item.Type,
                    TypeName = item.Type.Description(),
                    RuleNO = ruleEntity?.CouponCenterRuleNo,
                    GroupRuleNo = ruleEntity?.GroupRuleNo,
                    Verification = item.Verification,
                    PlatformType = item.PlatformType,
                    PlatformTypeDesc = ((Mc.CouponCenter.Enum.PlatformType)item.PlatformType).Description(),
                    LevelType = item.LevelType,
                    LevelTypeDesc = item.LevelType.Description()
                };

                #region 敏感数据处理
                if (string.IsNullOrEmpty(item.Mobile))
                {
                    cvplModel.Mobile = "---";
                }
                else
                {
                    cvplModel.Mobile = PrivacyDataBusiness.ReplaceMobile(cmsUser, item.Mobile, DataPermissionType.Query);
                }
                if (string.IsNullOrEmpty(item.NickName))
                {
                    cvplModel.NickName = "---";
                }
                else
                {
                    cvplModel.NickName = PrivacyDataBusiness.ReplaceNickName(cmsUser, item.NickName, DataPermissionType.Query);
                }
                #endregion

                mpverlst.Add(cvplModel);
            }

            return new MPResponse<List<CouponVerfPageListViewModel>>() { Data = mpverlst, Code = Code.Success, Message = Code.Success.Description(), Count = data.Item2 };
        }
    }
}
