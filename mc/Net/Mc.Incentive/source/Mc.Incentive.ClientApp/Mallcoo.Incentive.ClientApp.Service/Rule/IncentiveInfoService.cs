using System;
using System.Threading.Tasks;
using Mallcoo.Incentive.ClientApp.Repository;
using Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Rule;
using Mc.Incentive.ClientApp.Repository.Rule;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;

namespace Mc.Incentive.ClientApp.Service.Rule
{
    public class IncentiveInfoService
    {
        #region 仓储实例化
        /// <summary>
        /// 满赠基础信息-异步仓储
        /// </summary>
        private static IncentiveBaseRuleRepositoryAsync ibrRepAsync
        {
            get { return RepositoryContainer.Resolve<IncentiveBaseRuleRepositoryAsync>(); }
        }
        #endregion

        #region GetInstance

        private static readonly Lazy<IncentiveInfoService> _iiServiceLazy = new Lazy<IncentiveInfoService>(() => { return new IncentiveInfoService(); });

        public static IncentiveInfoService GetInstance
        {
            get { return _iiServiceLazy.Value; }
        }

        private IncentiveInfoService()
        {
        }

        #endregion GetInstance

        #region 满赠列表

        /// <summary>
        /// 满赠活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetIncentiveBaseListResponse> GetIncentiveBaseList(GetIncentiveBaseListParam request)
        {
            var response = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetIncentiveInfoListAsync(request);
            return response;
        }

        #endregion 满赠列表

        #region 满赠详情相关

        /// <summary>
        /// 获取满赠基本详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetIncentiveBaseInfoByIDResponse> GetIncentiveBaseInfoByID(GetIncentiveBaseInfoByIDParam request)
        {
            var response = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetIncentiveBaseInfoByIDAsync(request);
            return response;
        }

        /// <summary>
        /// 获取满足满赠活动条件的消费数据（聚合计算值）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMeetConditionByIBRIDResponse> GetMeetConditionByIBRID(GetMeetConditionByIBRIDParam request)
        {
            var response = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetMeetConditionByIBRIDAsync(request);
            return response;
        }

        /// <summary>
        /// 获取该满赠对应的活动规则列表（分页展示）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetIARListByIBRIDListResponse> GetIARListByIBRID(GetIARListByIBRIDParam request)
        {
            var response = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetIARListByIBRIDAsync(request);
            return response;
        }

        #endregion 满赠详情相关

        #region 满赠首页获取当前是否只有一个正在使用的满赠，或连一个可以展示在列表的满赠都没有
        /// <summary>
        /// 满赠首页获取当前是否只有一个正在使用的满赠，或连一个可以展示在列表的满赠都没有
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetIBRByIndexExistOneResponse> GetIBRByIndexExistOne(GetIBRByIndexExistOneParam request)
        {
            var response = new GetIBRByIndexExistOneResponse()
            {
                Data = new GetIBRByIndexExistOneModel()
            };

            var ibrList = await ibrRepAsync.GetTwoListByShowTime(request.MallID);
            //有且只有一个处于展示时间内的满赠
            if (ibrList?.Count == 1)
            {
                response.Data.IBRID = ibrList[0].ID;
                response.Data.IsOnlyOne = true;
                return response;
            }
            if (ibrList == null || ibrList.Count == 0)
            {
                response.Data.IsNone = true;
            }
            return response;
        }
        #endregion
    }
}