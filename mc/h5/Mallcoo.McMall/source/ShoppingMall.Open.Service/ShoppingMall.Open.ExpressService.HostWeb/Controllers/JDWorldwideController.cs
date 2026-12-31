using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.Open.Business.JDWorldwide;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.Open.ExpressService.HostWeb.Controllers
{
    /// <summary>
    /// 京东全球购 Controller
    /// </summary>
    public class JDWorldwideController : ApiController
    {
        #region JCQ消息通知

        #region 商品基础信息、价格信息变更MQ

        /// <summary>
        /// 云交易商品信息变更
        /// </summary>
        [System.Web.Http.HttpPost]
        [System.Web.Http.ActionName("JDWorldwide_Sku_Change")]
        [System.Web.Http.Route("API/JDWorldwide/JDWorldwide_Sku_Change")]
        public async Task<ResponseModel<CodeEnum>> JDWorldwide_Sku_Change()
        {
            return await JDWorldwideBusiness.GetInstance.JDWorldwide_Sku_Change();
        }

        /// <summary>
        /// 云交易商品价格变更
        /// </summary>
        [System.Web.Http.HttpPost]
        [System.Web.Http.ActionName("JDWorldwide_Sku_Price_Change")]
        [System.Web.Http.Route("API/JDWorldwide/JDWorldwide_Sku_Price_Change")]
        public async Task<ResponseModel<CodeEnum>> JDWorldwide_Sku_Price_Change()
        {
            return await JDWorldwideBusiness.GetInstance.JDWorldwide_Sku_Price_Change();
        }

        #endregion

        #region 正向订单MQ

        /// <summary>
        /// 云交易订单创建成功
        /// </summary>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [System.Web.Http.ActionName("JDWorldwide_Order_Create")]
        [System.Web.Http.Route("API/JDWorldwide/JDWorldwide_Order_Create")]
        public async Task<ResponseModel<CodeEnum>> JDWorldwide_Order_Create()
        {
            return await JDWorldwideBusiness.GetInstance.JDWorldwide_Order_Create();
        }

        /// <summary>
        /// 云交易订单取消成功
        /// </summary>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [System.Web.Http.ActionName("JDWorldwide_Order_Cancel")]
        [System.Web.Http.Route("API/JDWorldwide/JDWorldwide_Order_Cancel")]
        public async Task<ResponseModel<CodeEnum>> JDWorldwide_Order_Cancel()
        {
            return await JDWorldwideBusiness.GetInstance.JDWorldwide_Order_Cancel();
        }

        /// <summary>
        /// 云交易订单出库
        /// </summary>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [System.Web.Http.ActionName("JDWorldwide_Order_StockOut")]
        [System.Web.Http.Route("API/JDWorldwide/JDWorldwide_Order_StockOut")]
        public async Task<ResponseModel<CodeEnum>> JDWorldwide_Order_StockOut()
        {
            return await JDWorldwideBusiness.GetInstance.JDWorldwide_Order_StockOut();
        }

        #endregion

        #endregion

        #region 京东全球购商品

        #region 京东全球购商品库存校验扫描接口

        /// <summary>
        /// 京东全球购商品库存校验
        /// </summary>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [System.Web.Http.ActionName("JDWorldwideSkuScan")]
        [System.Web.Http.Route("API/JDWorldwide/JDWorldwideSkuScan")]
        public ResponseModel CPTSkuScan()
        {
            Task.Run(() =>
            {
                JDWorldwideBusiness.GetInstance.JDWorldwideSkuScan();
            });
            return new ResponseModel();
        }
        #endregion
        #endregion


        /// <summary>
        /// 获取code
        /// </summary>
        /// <param name="code"></param>
        /// <param name="state"></param>
        [HttpGet]
        [Route("API/JDWorldwide/AcceptCode")]
        public string AcceptCode(string code, string state)
        {
            return $"code:{code};state:{state}";
        }
    }
}