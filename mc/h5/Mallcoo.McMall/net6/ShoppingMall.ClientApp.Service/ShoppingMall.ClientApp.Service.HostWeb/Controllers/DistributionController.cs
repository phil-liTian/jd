using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Distribution;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 分销Controller
    /// </summary>
    [Route("[controller]/[action]")]
    public class DistributionController : BaseApiController
    {
        private DistributionService disService;
        public DistributionController()
        {
            disService = new DistributionService();
        }

        #region 分销活动列表，分销活动商品列表

        /// <summary>
        /// 分销活动列表
        /// </summary>
        /// <param name="perSize">每个活动最多获取的内容数量</param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<DisActivityListResponse> GetList(int perSize = 6, int pi = 1, int ps = 10)
        {
            return disService.GetList(MallID, perSize, pi, ps);
        }

        /// <summary>
        /// 分销活动商品列表
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<DisActivityResponse> GetDAByID(long id, int pi = 1, int ps = 10)
        {
            return disService.GetDAByID(MallID, id, pi, ps);
        }

        #endregion

        #region 分销商品进行分享

        /// <summary>
        /// 开始分享商品的分享
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<StartDisShareResponse> StartDisShare()
        {
            return disService.StartDisShare(MallID, UID);
        }

        #endregion
        
        #region 个人中心 - 推广

        /// <summary>
        /// 个人中心 - 推广
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<DisSummaryResponse> Summary()
        {
            return disService.Summary(MallID, UID);
        }

        #endregion

        #region 获取周期内的分销订单明细数据
        /// <summary>
        /// 获取周期内的订单明细数据
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<DisOrderDetailListResponse> DOrderDetailList(int year, int month = 0, int day = 0, int pi = 1, int ps = 10)
        {
            return disService.DOrderDetailList(MallID, UID, year, month, day, pi, ps);
        }
        #endregion
    }

}
