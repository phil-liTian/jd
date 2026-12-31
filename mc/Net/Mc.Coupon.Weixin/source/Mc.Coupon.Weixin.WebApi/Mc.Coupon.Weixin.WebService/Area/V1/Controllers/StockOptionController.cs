using Mc.Coupon.Weixin.WebApi.Business.V1;
using Mc.Coupon.Weixin.WebApi.ContractModel;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Stocks;
using Mc.Coupon.Weixin.WebApi.Service.V1;
using Mc.Coupon.Weixin.WebService.Controllers;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Coupon.Weixin.WebService.Area.V1.Controllers
{
    /// <summary>
    /// 券规则
    /// </summary>
    [RoutePrefix("Stock/Option/V1")]
    public class StockOptionController : BaseController
    {
        private static CardVoucherRuleBusiness business = new CardVoucherRuleBusiness();
        private static ErrorLogService errService = new ErrorLogService();
        /// <summary>
        /// 同步券配置到券规则表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("AsyncStockList")]
        public async Task<APIResponse> AsyncStockList(AsyncStocksParam request)
        {
            return await business.AsyncStockList(request);
        }

        /// <summary>
        /// 同步核销商户
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("AsyncStockJoinShop")]
        public async Task<APIResponse> AsyncStockJoinShop(AsyncStockJoinShopParam request)
        {
            return await business.AsyncStockJoinShop(request);
        }
        /// <summary>
        /// 下载微信券使用明细文件上传OSS
        /// </summary>
        /// <param name="stockId"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [Route("DownLoadStockFlow")]
        public async Task<APIResponse<DownloadResponse>> DownLoadStockFlow(DownloadParm request)
        {
            return await business.DownLoadStockFlow(request);
        }


        #region 更新最近1小时内微信新建的券
        /// <summary>
        /// 更新最近1小时内微信新建的券
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("AsyncStockByRecently")]
        public async Task<APIResponse> AsyncStockByRecently()
        {
            return await business.AsyncStockByRecently();
        }
        #endregion

        #region 更新指定商场的所有券模板
        /// <summary>
        /// 更新指定商场的所有券模板
        /// </summary>
        /// <param name="Request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AsyncStockByMall")]
        public async Task<APIResponse> AsyncStockByMall(AsyncStockByMallParam request)
        {
            return await business.AsyncStockByMall(request);
        }
        #endregion
    }
}
