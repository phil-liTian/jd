using System.Threading.Tasks;
using System.Web.Http;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Mc.Incentive.Service.HostCore.Controllers;
using Mc.Incentive.Service.Rule;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.Service.HostCore.Area.IncentiveInfo.V1
{
    /// <summary>
    /// 满赠活动信息Controller V1
    /// </summary>
    [Route("IncentiveInfo/V1")]
    public class IncentiveInfoV1Controller : BaseController
    {
        /// <summary>
        /// 满赠活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("GetList")]
        [HttpPost]
        public async Task<GetIncentiveBaseListResponse> GetList(GetIncentiveBaseListParam request)
        {
            var response = new GetIncentiveBaseListResponse();

            request.CorrectPageIndex(); // 纠正PageIndex无效值，无效则重置为1
            if (!request.IsValid())
            {
                response.SetParamError();
                return response;
            }

            if (request.GroupID <= 0)
            {
                request.GroupID = await MallService.GetInstance.GetGroupID(request.MallID);
            }

            response = await IncentiveInfoService.Instance.GetIncentiveBaseListAsync(request);
            return response;
        }

        /// <summary>
        /// 根据ID满赠活动基本信息展示
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("GetIncentiveBaseInfoByID")]
        [HttpPost]
        public async Task<GetIncentiveBaseInfoByIDResponse> GetIncentiveBaseInfoByID(GetIncentiveBaseInfoByIDParam request)
        {
            var response = new GetIncentiveBaseInfoByIDResponse();
            if (!request.IsValid())
            {
                response.SetParamError();
                return response;
            }

            response = await IncentiveInfoService.Instance.GetIncentiveBaseInfoByIDAsync(request);
            return response;
        }

        /// <summary>
        /// 获取满足满赠活动条件的消费数据（聚合计算值）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("GetMeetConditionByIBRID")]
        [HttpPost]
        public async Task<GetMeetConditionByIBRIDResponse> GetMeetConditionByIBRID(GetMeetConditionByIBRIDParam request)
        {
            var response = new GetMeetConditionByIBRIDResponse();
            if (!request.IsValid())
            {
                response.SetParamError();
                return response;
            }

            response = await IncentiveInfoService.Instance.GetMeetConditionByIBRID(request);
            return response;
        }

        /// <summary>
        /// 获取该满赠对应的活动规则列表（分页展示）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("GetIARListByIBRID")]
        [HttpPost]
        public async Task<GetIARListByIBRIDListResponse> GetIARListByIBRID(GetIARListByIBRIDParam request)
        {
            var response = new GetIARListByIBRIDListResponse();

            request.CorrectPageIndex(); // 纠正PageIndex无效值，无效则重置为1
            if (!request.IsValid())
            {
                response.SetParamError();
                return response;
            }

            response = await IncentiveInfoService.Instance.GetIARListByIBRID(request);
            return response;
        }
    }
}