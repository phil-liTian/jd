using Mc.Mobile.API.Util.Controllers;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;


namespace Mc.Park.ClientApp.WebApi.Controllers
{
    /// <summary>
    /// 统计
    /// 订单状态ParkOrderStatus 1|未支付，2|已支付，3|交易成功，4|交易失败
    /// </summary>
    public class StatisticController : BasicApiController
    {
        static StatisticService statisticService = new StatisticService();

        /// <summary>
        /// 订单统计添加记录
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AddOrderStatistics(int category)
        {
            await statisticService.AddOrderStatistics(category);
            return new ResponseModel() { Code = 1 };
        }

        [HttpPost]
        public async Task<GetOrderStatisticsResponse> GetOrderStatistics(GetOrderStatisticsRequest request)
        {
            var result = await statisticService.GetOrderStatistics(request.Category, request.StartTime, request.EndTime);
            return result;
        }

        [HttpPost]
        public async Task<ResponseModel> Test(int category, int add = 2)
        {
            await statisticService.Test(category, add);
            return new ResponseModel() { Code = 1 };
        }
    }
}