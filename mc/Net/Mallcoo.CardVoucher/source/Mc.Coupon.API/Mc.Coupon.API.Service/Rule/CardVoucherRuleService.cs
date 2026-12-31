using Mc.CardVoucher.API.Business;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.Rule;
using Mc.Coupon.API.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service.Rule
{
    /// <summary>
    /// 卡券模板service
    /// </summary>
    public class CardVoucherRuleService
    {
        #region GetInstance
        private static Lazy<CardVoucherRuleService> _lazy = new Lazy<CardVoucherRuleService>(() => { return new CardVoucherRuleService(); });
        public static CardVoucherRuleService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        #endregion

        #region 初始化
        /// <summary>
        /// 卡券模板-异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRepAsync = RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();
        #endregion

        /// <summary>
        /// 根据卡券模板ID或者编号获取其对应的卡券实体
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="ruleNo">券模板编号</param>
        /// <returns></returns>
        public async Task<CardVoucherRule> GetByRuleNoOrID(long mallID, long cvrID, string ruleNo)
        {
            CardVoucherRule cvr = null;
            if (cvrID > 0)
            {
                cvr = await cvrRepAsync.GetByCVRIDAndMallID(cvrID, mallID);
            }
            else
            {
                cvr = await cvrRepAsync.GetByRuleNoAndMallID(ruleNo, mallID);
            }

            return cvr;
        }

        #region 根据券模板ID集合获取对应的券模板完整信息集合
        /// <summary>
        /// 根据券模板ID集合获取对应的券模板完整信息集合
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<APIResponse<List<GetRuleListByIDsModel>>> GetListByIDs(GetRuleListByIDsParam request)
        {
            APIResponse<List<GetRuleListByIDsModel>> response = new APIResponse<List<GetRuleListByIDsModel>>();

            #region 基础参数校验
            if (request == null || request.RuleIDs == null || request.RuleIDs.Count == 0)
            {
                response.Code = ClientCode.APIClientCode.ParamError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            List<CardVoucherRule> ruleList = await cvrRepAsync.GetListByIDList(request.RuleIDs);
            if (ruleList == null || ruleList.Count == 0)
            {
                response.Code = ClientCode.APIClientCode.DataIsNull;
                response.Message = response.Code.Description();
                return response;
            }

            #region 拼接结果集
            response.Data = new List<GetRuleListByIDsModel>();
            foreach (var rule in ruleList)
            {
                GetRuleListByIDsModel ruleModel = Mc.Util.ModelConverter.ConvertObject<CardVoucherRule, GetRuleListByIDsModel>(rule);
                ruleModel.RuleID = rule.ID;
                //券模板有效期描述
                ruleModel.ValidityDateDesc = CouponBusiness.GetUseSpanDsc(rule.IndateType, rule.FixedDateBegin, rule.FixedDateEnd, rule.DelayEffectiveDays, rule.DelayEffectiveTime, rule.EffectiveDays, rule.EffectiveTime, rule.DateCycleType);
                response.Data.Add(ruleModel);
            }
            #endregion

            return response;
        }
        #endregion

        #region 根据后台查询条件获取券模板

        /// <summary>
        /// 根据后台查询条件获取券模板
        /// </summary>
        /// <param name="request"></param>
        /// <returns>GetRulesModel对应到CouponCenter.Service中的InnerGetRulesModel</returns>
        public async Task<APIResponse<GetRulesModel>> GetRules(GetRulesParam request)
        {
            APIResponse<GetRulesModel> response = new APIResponse<GetRulesModel>();

            #region 参数校验
            if (request == null || (request.MallID <= 0 && request.GroupID <= 0) || request.BlevelType <= 0)
            {
                response.Code = ClientCode.APIClientCode.ParamError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            #region 查询逻辑
            CardVoucherRule CVRule = new CardVoucherRule()
            {
                MallID = request.MallID,
                GroupID = request.GroupID,
                ShopID = request.ShopID,
                Name = request.Name,
                RuleNo = request.PlatformRuleNo,
                GroupRuleNo = request.GroupRuleNo,
                Verification = (VerificationType)request.Verification,
                State = (Mc.CardVoucher.Enum.State)request.CardVoucherRuleStatus,
                FixedDateEnd = DateTime.Now
            };
            List<CardVoucherType> typeList = TypeToList(request.Type);

            var data = await cvrRepAsync.GetRules(CVRule, typeList, request.CreateTimeStart, request.CreateTimeEnd,request.UpdateTimeStart,request.UpdateTimeEnd
                , null, request.pageSize, request.pageIndex, 0, request.isOnlyValidData, request.BlevelType, request.ApplyChannelList);
            #endregion

            #region 拼接结果集
            response.Data = new GetRulesModel();
            foreach (var item in data.Item1)
            {
                GetRules_Out outData = Mc.Util.ModelConverter.ConvertObject<CardVoucherRule, GetRules_Out>(item);
                outData.YXQ = CouponBusiness.GetUseSpanDsc(item.IndateType, item.FixedDateBegin, item.FixedDateEnd, item.DelayEffectiveDays, item.DelayEffectiveTime, item.EffectiveDays, item.EffectiveTime, item.DateCycleType);

                outData.Desc = CouponBusiness.GenerateCouponDesc(item);

                response.Data.GetRulesList.Add(outData);
            }

            response.Data.Count = data.Item2;

            #endregion

            return response;
        }

        #region 将券类别从字符串转换为对应集合
        /// <summary>
        /// 将券类别从字符串转换为对应集合
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private List<CardVoucherType> TypeToList(string type)
        {
            List<CardVoucherType> typeList = new List<CardVoucherType>();
            if (!string.IsNullOrWhiteSpace(type))
            {
                string[] strs = type.Split(',');
                foreach (string item in strs)
                {
                    if (Convert.ToInt32(item) > 0)
                    {
                        typeList.Add((CardVoucherType)Convert.ToInt32(item));
                    }
                }
            }
            else
            {
                typeList.Add(CardVoucherType.Vouchers);
                typeList.Add(CardVoucherType.DiscountCoupon);
                typeList.Add(CardVoucherType.ExchangeVoucher);
                typeList.Add(CardVoucherType.Coupon);
                typeList.Add(CardVoucherType.ParkingTicket);
            }

            return typeList;
        }
        #endregion

        #endregion


        #region 获取指定集团券模板下分配到商场的券模板基础信息
        /// <summary>
        /// 获取指定集团券模板下分配到商场的券模板基础信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<GetDistributionForGroupRuleModel>>> GetDistributionForGroupRule(GetDistributionForGroupRuleRequest request)
        {
            APIResponse<List<GetDistributionForGroupRuleModel>> response = new APIResponse<List<GetDistributionForGroupRuleModel>>();
            //入参校验
            if (request == null || string.IsNullOrWhiteSpace(request.GroupRuleNo))
            {
                return response.SetResponse(ClientCode.APIClientCode.ParamError);
            }

            List<CardVoucherRule> ruleList = await cvrRepAsync.GetBaseBelongListForGroupRule(request);
            if (ruleList.Count == 0)
            {
                return response.SetResponse(ClientCode.APIClientCode.Success, "未获取到任何分配的券数据");
            }

            #region 结果集拼接
            List<GetDistributionForGroupRuleModel> modelList = new List<GetDistributionForGroupRuleModel>(ruleList.Count);
            foreach (CardVoucherRule rule in ruleList)
            {
                GetDistributionForGroupRuleModel model = new GetDistributionForGroupRuleModel()
                {
                    MallID = rule.MallID,
                    MallRuleNo = rule.RuleNo,
                    StoreCount = rule.StoreCount,
                    StoreOverCount = rule.StoreOverCount
                };
                modelList.Add(model);
            }
            #endregion

            response.Data = modelList;
            return response;
        }
        #endregion
    }
}
