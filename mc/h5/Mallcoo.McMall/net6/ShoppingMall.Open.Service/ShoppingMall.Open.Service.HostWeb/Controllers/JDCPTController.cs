using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.Open.Business;

namespace ShoppingMall.Open.Service.HostWeb.Controllers
{
    /// <summary>
    /// 开普勒商品
    /// </summary>
    public class JDCPTController : BaseController
    {
        #region JCQ消息通知

        #region 商品基础信息、价格信息变更MQ

        /// <summary>
        /// 云交易商品信息变更
        /// </summary>
        [HttpPost]
        [ActionName("CT_Sku_Change")]
        [Route("API/JDCPT/CT_Sku_Change")]
        public async Task<ResponseModel<CodeEnum>> CT_Sku_Change()
        {
            return await JDCPTBusiness.GetInstance.CT_Sku_Change();
        }

        /// <summary>
        /// 云交易商品价格变更
        /// </summary>
        [HttpPost]
        [ActionName("CT_Sku_Price_Change")]
        [Route("API/JDCPT/CT_Sku_Price_Change")]
        public async Task<ResponseModel<CodeEnum>> CT_Sku_Price_Change()
        {
            return await JDCPTBusiness.GetInstance.CT_Sku_Price_Change();
        }

        #endregion

        #region 正向订单MQ

        /// <summary>
        /// 云交易订单创建成功
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ActionName("CT_Order_Create")]
        [Route("API/JDCPT/CT_Order_Create")]
        public async Task<ResponseModel<CodeEnum>> CT_Order_Create()
        {
            return await JDCPTBusiness.GetInstance.CT_Order_Create();
        }

        /// <summary>
        /// 云交易订单支付成功
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ActionName("CT_Order_Pay")]
        [Route("API/JDCPT/CT_Order_Pay")]
        public async Task<ResponseModel<CodeEnum>> CT_Order_Pay()
        {
            return await JDCPTBusiness.GetInstance.CT_Order_Pay();
        }

        /// <summary>
        /// 云交易订单取消成功
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ActionName("CT_Order_Cancel")]
        [Route("API/JDCPT/CT_Order_Cancel")]
        public async Task<ResponseModel<CodeEnum>> CT_Order_Cancel()
        {
            return await JDCPTBusiness.GetInstance.CT_Order_Cancel();
        }

        /// <summary>
        /// 云交易订单出库
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ActionName("CT_Order_StockOut")]
        [Route("API/JDCPT/CT_Order_StockOut")]
        public async Task<ResponseModel<CodeEnum>> CT_Order_StockOut()
        {
            return await JDCPTBusiness.GetInstance.CT_Order_StockOut();
        }

        #endregion

        #region 逆向订单MQ
        /// <summary>
        /// 售后服务单创建成功
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ActionName("CT_AFS_CREATE")]
        [Route("API/JDCPT/CT_AFS_CREATE")]
        public async Task<ResponseModel<CodeEnum>> CT_AFS_CREATE()
        {
            return await JDCPTBusiness.GetInstance.CT_AFS_CREATE();
        }

        /// <summary>
        /// 退款成功MQ
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ActionName("CT_Order_Refund")]
        [Route("API/JDCPT/CT_Order_Refund")]
        public async Task<ResponseModel<CodeEnum>> CT_Order_Refund()
        {
            return await JDCPTBusiness.GetInstance.CT_Order_Refund();
        }

        /// <summary>
        /// 售后单全流程MQ
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ActionName("CT_AFS_STEP_Result")]
        [Route("API/JDCPT/CT_AFS_STEP_Result")]
        public async Task<ResponseModel<CodeEnum>> CT_AFS_STEP_Result()
        {
            return await JDCPTBusiness.GetInstance.CT_AFS_STEP_Result();
        }
        #endregion

        #endregion

        #region 开普勒商品

        #region 开普勒商品库存校验扫描接口

        /// <summary>
        /// 开普勒商品库存校验
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ActionName("CPTSkuScan")]
        [Route("API/JDCPT/CPTSkuScan")]
        public ResponseModel CPTSkuScan()
        {
            Task.Run(() =>
            {
                JDCPTBusiness.GetInstance.CPTSkuScan();
            });
            return new ResponseModel();
        }
        #endregion
        #endregion
    }
}