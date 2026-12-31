using Mc.Incentive.ClientApp.Service.Rule;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 满赠信息展示
    /// </summary>
    public class IncentiveInfoController : BaseApiController
    {
        #region 满赠活动列表相关

        /// <summary>
        /// 满赠活动列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetIncentiveBaseListResponse> GetList(GetIncentiveBaseListParam request)
        {
            var response = await IncentiveInfoService.GetInstance.GetIncentiveBaseList(request);
            return response;
        }

        #endregion 满赠活动列表相关

        #region 满赠详情相关

        /// <summary>
        /// 满赠基本信息展示
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetIncentiveBaseInfoByIDResponse> GetIncentiveBaseInfoByID(GetIncentiveBaseInfoByIDParam request)
        {
            var response = await IncentiveInfoService.GetInstance.GetIncentiveBaseInfoByID(request);
            return response;
        }

        /// <summary>
        /// 获取满足满赠活动条件的消费数据（聚合计算值）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetMeetConditionByIBRIDResponse> GetMeetConditionByIBRID(GetMeetConditionByIBRIDParam request)
        {
            request.UserID = UID;
            var response = await IncentiveInfoService.GetInstance.GetMeetConditionByIBRID(request);
            return response;
        }

        /// <summary>
        /// 获取该满赠对应的活动规则列表（分页展示）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<GetIARListByIBRIDListResponse> GetIARListByIBRID(GetIARListByIBRIDParam request)
        {
            request.UserID = UID;
            var response = await IncentiveInfoService.GetInstance.GetIARListByIBRID(request);
            return response;
        }
        #endregion
    }
}