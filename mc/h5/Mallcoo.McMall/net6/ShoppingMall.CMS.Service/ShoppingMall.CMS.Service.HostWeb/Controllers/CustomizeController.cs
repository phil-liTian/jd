using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 定制化的一些接口
    /// </summary>
    public class CustomizeController : BaseApiController
    {
        #region 获取商场的订单汇总数据

        /// <summary>
        /// 获取商场的订单汇总数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions]
        [CheckUltraVires]
        public Result GetMallTradeStatistic(MallTradeDataRequest request)
        {
            return CustomizeBusiness.GetInstance.GetMallTradeStatistic(request);
        }

        #endregion
    }
}