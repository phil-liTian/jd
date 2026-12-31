using Mc.Incentive.Entity;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Mc.Incentive.Service.Repository.Rule;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.Rule
{
    /// <summary>
    /// 获取满赠规则信息 service
    /// </summary>
    public class RuleInfoService
    {
        #region GetInstance
        private static Lazy<RuleInfoService> _lazy = new Lazy<RuleInfoService>(() => { return new RuleInfoService(); });
        public static RuleInfoService GetInstance => _lazy.Value;
        private RuleInfoService() { }
        #endregion

        #region Init
        /// <summary>
        /// 满赠基础规则表 - 异步仓储实例
        /// </summary>
        private IncentiveBaseRuleRepositoryAsync IncentiveBaseRuleRepAsync => RepositoryContainer.Resolve<IncentiveBaseRuleRepositoryAsync>();

        /// <summary>
        /// 满赠高级规则表 异步仓储实例
        /// </summary>
        private IncentiveAdvancedRuleRepositoryAsync IncentiveAdvancedRuleRepAsync => RepositoryContainer.Resolve<IncentiveAdvancedRuleRepositoryAsync>();
        #endregion

        #region 获取满赠规则列表，支持分页
        /// <summary>
        /// 获取满赠规则列表，支持分页
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<GetRuleInfoListResponse> GetRuleInfoList(GetRuleInfoListRequest request)
        {
            GetRuleInfoListResponse response = new GetRuleInfoListResponse();

            #region 基础参数校验
            if (request == null || request.PageIndex <= 0 || request.IsNonOnlyMallAndGroup())
            {
                response.Code = Code.ServiceCode.ParamsError;
                response.Message = response.Code.GetDesc();
                return response;
            }
            #endregion
            if (request.GroupID <= 0)
            {
                request.GroupID = await MallService.GetInstance.GetGroupID(request.MallID);
            }

            #region 获取满赠规则数据
            //获取当前查询条件下的总条数
            long count = await IncentiveBaseRuleRepAsync.GetPageCount(request);
            //获取满赠基础规则数据
            List<IncentiveBaseRule> baseList = await IncentiveBaseRuleRepAsync.GetPageList(request);
            //获取对应满赠高级规则数据
            IEnumerable<long> ibrIDs = baseList.Select(x => x.ID);
            List<IncentiveAdvancedRule> advancedList = await IncentiveAdvancedRuleRepAsync.GetListByIBRIDs(ibrIDs);
            if (count == 0 || advancedList == null || advancedList.Count == 0)
            {
                response.Code = Code.ServiceCode.DataIsNull;
                response.Message = response.Code.GetDesc();
                return response;
            }
            #endregion

            #region 拼接结果集
            response.Data = new GetRuleInfoListModel()
            {
                Count = count,
                GetRuleInfoList = new List<GetRuleInfoModel>()
            };
            foreach (var baseRule in baseList)
            {
                //获取基础规则下对应的高级规则
                List<IncentiveAdvancedRule> advanceRuleForBaseList = advancedList.Where(x => x.IBRID == baseRule.ID).ToList();

                #region 拼接基础规则
                GetRuleInfoModel ruleInfo = new GetRuleInfoModel()
                {
                    GroupID = baseRule.GroupID,
                    MallID = baseRule.MallID,
                    IBRID = baseRule.ID,
                    IBRName = baseRule.Name,
                    IsExtraChance = baseRule.IsExtraChance,
                    EnableBeginTime = baseRule.EnableBeginTime,
                    EnableEndTime = baseRule.EnableEndTime,
                    ShowBeginTime = baseRule.ShowBeginTime,
                    ShowEndTime = baseRule.ShowEndTime,
                    State = baseRule.State,
                    CalcuRuleDesc = Mc.Incentive.Business.RuleBusiness.GetCalcuRuleDesc(baseRule.IsActivityHeapConsume, baseRule.IsEverydayHeapConsume, baseRule.IsSingleConsume),
                    CalcuWayDesc = Mc.Incentive.Business.RuleBusiness.GetCalcuWayDesc(baseRule.IsConsumeQuota, baseRule.IsConsumeMoney, baseRule.IsConsumeScore, baseRule.IsConsumeNumber)
                };
                #endregion

                #region 拼接高级规则
                if (advanceRuleForBaseList != null && advanceRuleForBaseList.Count > 0)
                {
                    ruleInfo.GetRuleAdvancedList = new List<GetRuleAdvancedModel>();
                    foreach (var advanceRule in advanceRuleForBaseList)
                    {
                        ruleInfo.GetRuleAdvancedList.Add(new GetRuleAdvancedModel()
                        {
                            IARID = advanceRule.ID,
                            IARName = advanceRule.Name
                        });
                    }
                }
                #endregion

                response.Data.GetRuleInfoList.Add(ruleInfo);
            }
            #endregion

            return response;
        }
        #endregion
    }
}
