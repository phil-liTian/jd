using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.MP.Code;
using Mc.Coupon.Weixin.MP.ContractModel;
using Mc.Coupon.Weixin.MP.Repository;
using Mc.CouponCodeExport.Contract.Response;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.MP.Service
{
    /// <summary>
    /// 券规则管理服务
    /// </summary>
    public class CardVoucherRuleService
    {
        #region 仓储
        private CardVoucherRuleRepoAsync ruleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CardVoucherRuleRepoAsync>();
            }
        }
        private MallRepoAsync mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepoAsync>();
            }
        }
        #endregion

        public async Task<MPResponse<List<CardVoucherRuleViewModel>>> GetNoneResponse()
        {
            return new MPResponse<List<CardVoucherRuleViewModel>>
            {
                Data = new List<CardVoucherRuleViewModel>(),
                Count = 0
            };
        }

        public async Task<MPResponse<List<CardVoucherRuleViewModel>>> GetRuleListAsync(List<long> currentUserMallList, long mallID, string ruleID, string ruleNo, string ruleName, int? stockStatus, int pageIndex = 1, int pageSize = 10)
        {
            var result = new MPResponse<List<CardVoucherRuleViewModel>>();
            try
            {
                Tuple<List<CardVoucherRule>, long> data = await ruleRepo.GetRuleListAsync(currentUserMallList, mallID, ruleID, ruleNo, ruleName, stockStatus, pageIndex, pageSize);
                #region 获取其对应的券码导出配置信息
                List<CodeBaseInfoDto> codeInfoList = await GetCodePutInByRules(mallID, data.Item1);
                #endregion
                result.Data = new List<CardVoucherRuleViewModel>();

                foreach (var entity in data.Item1)
                {
                    CardVoucherRuleViewModel ruleModel = new CardVoucherRuleViewModel
                    {
                        ID = entity.ID,
                        RuleID = entity.RuleID,
                        RuleNo = entity.RuleNo,
                        RuleName = entity.RuleName,
                        MallID = entity.MallID,
                        MallName = entity.MallName,
                        TypeName = entity.Type.Description(),
                        AvailableTime = entity.AvailableBeginTime.ToString("yyyy-MM-dd") + " 至 " + entity.AvailableEndTime.ToString("yyyy-MM-dd"),
                        StockStatusName = entity.StockStatus.Description(),
                        StockStatus = (int)entity.StockStatus,
                        StoreCount = entity.StoreCount,
                        StoreOverCount = entity.StoreOverCount,
                        DistributedCoupons = entity.DistributedCoupons,
                        IsAvailable = GetRuleAvailable(entity)
                    };
                    #region 判断当前券模板是否进行过券码投放和领取码设置
                    HaveCodePutIn(ruleModel, codeInfoList);
                    #endregion


                    result.Data.Add(ruleModel);
                }

                result.Count = data.Item2;

            }
            catch
            {
            }
            return result;
        }

        /// <summary>
        /// 获取券模板是否可用
        /// </summary>
        /// <param name="rule"></param>
        /// <returns></returns>
        private bool GetRuleAvailable(CardVoucherRule rule)
        {
            if (rule.State == Enum.State.Normal && rule.StockStatus == Enum.WxCoupon.WxStockStatus.running)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 如果是商场层自己的券模板，则获取其对应的券码投放信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="newData"></param>
        /// <returns></returns>
        private async Task<List<CodeBaseInfoDto>> GetCodePutInByRules(long mallID, List<CardVoucherRule> ruleList)
        {

            var request = new CouponCodeExport.Contract.Request.GetCodeInfoByRulesRequest()
            {
                MallId = mallID,
                PlatformType = Util.WxInstance.PLATFORM_TYPE_WX,
                RuleNos = ruleList.Select(x => x.RuleID).ToList()
            };
            var resposne = await Mc.CouponCodeExport.Client.ApiClient.GetInstance.GetCodeInfoByRulesAsync(request);
            if (resposne.Code != (int)MPCode.Success || resposne.Data.BizCode != (int)MPCode.Success || resposne.Data.Data == null)
            {
                return new List<CodeBaseInfoDto>();
            }

            return resposne.Data.Data;
        }

        /// <summary>
        /// 指定券模板是否有配置过券码导出
        /// </summary>
        /// <param name="ruleModel"></param>
        /// <param name="codeInfoList"></param>
        /// <returns></returns>
        private void HaveCodePutIn(CardVoucherRuleViewModel ruleModel, List<CodeBaseInfoDto> codeInfoList)
        {
            CodeBaseInfoDto codeInfo = codeInfoList.FirstOrDefault(x => x.RuleNo == ruleModel.RuleID);
            if (codeInfo == null)
            {
                return;
            }

            ruleModel.IsCodePutIn = codeInfo.HaveCodePutIn;
            ruleModel.CodePutInCount = codeInfo.CodePutInCount;
            ruleModel.IsGetCode = codeInfo.HaveGetCode;
        }

        public async Task<MPResponse> BindMall(long id, long mallId, string mallName, long userId, string userName)
        {
            var rtn = new MPResponse();
            var rule = await ruleRepo.GetAsync(id);
            if (rule == null || rule.StockStatus == Enum.WxCoupon.WxStockStatus.audit || rule.StockStatus == Enum.WxCoupon.WxStockStatus.unactivated)
            {
                //未激活和待审核的券规则不绑定

                rtn.Code = MPCode.Fail;
                rtn.Message = "该券规则现在无法绑定商场";
                return rtn;
            }
            var mall = await mallRepo.GetAsync(mallId);
            //券模板绑定商场
            var result = await ruleRepo.BindMall(id, mall.ID, mall.Name, mall.Logo, userId, userName);
            if (result)
            {
                rtn.Code = MPCode.Success;
                return rtn;
            }
            else
            {
                rtn.Code = MPCode.Fail;
                rtn.Message = "券规则商场绑定失败";
                return rtn;
            }
        }

        public async Task<CardVoucherRule> GetRuleById(long id)
        {
            return await ruleRepo.GetAsync(id);
        }

        /// <summary>
        /// 券模板自动补全
        /// </summary>
        /// <param name="name"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherRule>> RuleAutoComplete(string name, int limit)
        {
            return await ruleRepo.RuleAutoComplete(name, limit);
        }
    }
}