using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Common
{
    public static class JDUrlConfig
    {

        #region 京东江湖商品API

        #region 商品API

        /// <summary>
        /// 商品组编号列表接口
        /// </summary>
        public const string FindWareGroups = "sc/sku/read/findWareGroups";

        /// <summary>
        /// 商品组商品列表接口
        /// </summary>
        public const string FindSkusByGroupCode = "sc/sku/read/findSkusByGroupCode";

        /// <summary>
        /// 商品详情接口
        /// </summary>
        public const string FindSkuInfo = "sc/sku/read/findSkuInfo";

        /// <summary>
        /// 商品详情图列表
        /// </summary>
        public const string FindSkuDetailImgList = "sc/sku/read/findSkuDetailImgList";

        /// <summary>
        ///  一级地址查询接口
        /// </summary>
        public const string ProvinceQuery = "sc/address/read/provinceQuery";

        /// <summary>
        ///  二级地址查询接口
        /// </summary>
        public const string CityQuery = "sc/address/read/cityQuery";

        /// <summary>
        ///  三级地址查询接口
        /// </summary>
        public const string CountyQuery = "sc/address/read/countyQuery";

        /// <summary>
        ///  四级地址查询接口
        /// </summary>
        public const string TownQuery = "sc/address/read/townQuery";

        /// <summary>
        /// 运费查询接口
        /// </summary>
        public const string FreightQuery = "sc/sku/read/freightQuery";

        /// <summary>
        /// 库存查询接口
        /// </summary>
        public const string StockQuery = "sc/sku/read/stockQuery";

        #endregion

        #region AccessToken
        /// <summary>
        /// 获取AccessToken
        /// </summary>
        public const string AuthAccessToken = "auth/accessToken";

        /// <summary>
        ///  使用 Refresh Token 刷新 Access Token
        /// </summary>
        public const string OAuth2RefreshToken = "oauth2/refreshToken";

        #endregion

        #region 订单API

        /// <summary>
        /// 商品供应链下单
        /// </summary>
        public const string OrderCreate = "sc.trade.order.create.action";

        /// <summary>
        /// 取消订单&退款接口
        /// </summary>
        public const string OrderCancel = "sc.order.afs.write.cancelOrder.action";
        
        /// <summary>
        /// 订单确认，确认之后不能通过API取消订单，确认成功后会扣款，可以理解为支付接口
        /// </summary>
        public const string OrderSubmit = "sc.trade.order.submit.action";

        /// <summary>
        /// 确认订单扣款失败，可以重新发起支付
        /// </summary>
        public const string OrderPay = "sc.trade.order.pay.action";

        /// <summary>
        /// 根据订单id查询订单详情接口
        /// </summary>
        public const string OrderQueryDetail = "sc.order.queryDetail.action";

        /// <summary>
        /// 地址详情转换京东地址编码
        /// </summary>
        public const string GetJDAddressFromAddress = "sc.order.address.getJDAddressFromAddress.action";

        /// <summary>
        /// 查询账户余额接口
        /// </summary>
        public const string GetBalance = "sc.account.balance.action";

        /// <summary>
        /// 查询配送信息接口
        /// </summary>
        public const string LogisticsQuery = "sc.logistics.query.action";

        #endregion

        #region 售后API

        /// <summary>
        /// 查询商品是否可退货
        /// </summary>
        public const string SaleGetAfsSaleType = "sc.order.afs.sale.getAfsSaleType.action";

        /// <summary>
        /// 申请售后
        /// </summary>
        public const string SaleApply = "sc.order.afs.sale.apply.action";

        /// <summary>
        /// 取消售后
        /// </summary>
        public const string SaleCancel = "sc.order.afs.sale.cancel.action";

        /// <summary>
        /// 确认售后单
        /// </summary>
        public const string SaleConfirm = "sc.order.afs.sale.confirm.action";

        /// <summary>
        /// 查询服务单概要
        /// </summary>
        public const string SaleSelect = "sc.order.afs.sale.select.action";

        /// <summary>
        /// 根据订单号查询服务单-可查询审核中的服务单
        /// </summary>
        public const string SaleGetAfsService = "sc.order.afs.sale.getAfsService.action";

        /// <summary>
        /// 查询服务单
        /// </summary>
        public const string SaleDetailInfo = "sc.order.afs.sale.detailInfo.action";

        #endregion

        #endregion

        #region 京东速配API

        /// <summary>
        /// 京东速配下单
        /// </summary>
        public const string CrowdReceive = "jingdong.ldop.crowd.receive";

        /// <summary>
        /// 门店信息同步
        /// </summary>
        public const string StoreDataSync = "jingdong.o2o.alpha.storeDataSync";

        /// <summary>
        /// 运力校验
        /// </summary>
        public const string CheckPushWaybill = "jingdong.o2o.alpha.checkPushWaybill";

        /// <summary>
        /// 预估运费接口
        /// </summary>
        public const string GetComputerExpectAmount = "jingdong.ccjfdata.getComputerExpectAmount";

        /// <summary>
        /// 确认收获接口
        /// </summary>
        public const string InboundOrder = "jingdong.ql.o2o.api.inboundOrder";

        /// <summary>
        /// 取消京东速配单
        /// </summary>
        public const string JDSendCancel = "jingdong.ldop.crowd.cancel";

        #endregion

        #region 京东开普勒商品API

        #region 商品API

        /// <summary>
        /// 获取渠道商品列表API
        /// </summary>
        public const string CPT_GetSkuList = "jingdong.ctp.ware.sku.getSkuList";

        /// <summary>
        /// 批量获取商品价格API
        /// </summary>
        public const string CPT_GetSkuPriceInfoList = "jingdong.ctp.ware.price.getSkuPriceInfoList";

        /// <summary>
        /// 获取商品详情信息API
        /// </summary>
        public const string CPT_GetSkuDetail = "jingdong.ctp.ware.sku.getSkuDetail";

        /// <summary>
        /// 获取兄弟sku列表api
        /// </summary>
        public const string CPT_GetBrotherList = "jingdong.ctp.ware.sku.getBrotherList";

        #endregion

        #region 订单API

        /// <summary>
        /// 获取库存状态API
        /// </summary>
        public const string CPT_QueryAreaStockState = "jingdong.ctp.ware.stock.queryAreaStockState";

        /// <summary>
        ///  获取配送方式API
        /// </summary>
        public const string CPT_GetShipmentType = "jingdong.ctp.order.getShipmentType";

        /// <summary>
        /// 订单创建API
        /// </summary>
        public const string CPT_SubmitOrder = "jingdong.ctp.order.submitOrder";

        /// <summary>
        /// 获取运费API
        /// </summary>
        public const string CPT_GetFreightFee = "jingdong.ctp.order.getFreightFee";

        /// <summary>
        /// 获取订单物流轨迹API
        /// </summary>
        public const string CPT_GetLogistics = "jingdong.ctp.order.getLogistics";

        /// <summary>
        /// 订单确认收货API
        /// </summary>
        public const string CPT_ConfirmDelivery = "jingdong.ctp.order.confirmDelivery";
        #endregion

        #region 售后

        /// <summary>
        /// 查询订单是否可申请售后API
        /// </summary>
        public const string CPT_GetIsCanApplyInfo = "jingdong.ctp.afs.operate.apply.getIsCanApplyInfo";

        /// <summary>
        /// 获取售后申请原因列表API
        /// </summary>
        public const string CPT_GetApplyReason = "jingdong.ctp.afs.operate.apply.getApplyReason";

        /// <summary>
        /// 售后服务单申请API 
        /// </summary>
        public const string CPT_CreateAfsApply = "jingdong.ctp.afs.operate.apply.createAfsApply";

        /// <summary>
        /// 售后服务单取消API 
        /// </summary>
        public const string CPT_CancelAfsService = "jingdong.ctp.afs.servicenbill.cancelAfsService";

        /// <summary>
        /// 获取售后服务单回寄地址API
        /// </summary>
        public const string CPT_GetLogisticsAddress = "jingdong.ctp.afs.logistics.getLogisticsAddress";

        /// <summary>
        /// 回传客户发货信息API 
        /// </summary>
        public const string CPT_PostBackLogisticsBillParam = "jingdong.ctp.afs.logistics.postBackLogisticsBillParam";

        /// <summary>
        /// 获取售后服务单详情API 
        /// </summary>
        public const string CPT_GetAfsServiceDetail = "jingdong.ctp.afs.servicenbill.getAfsServiceDetail";
        #endregion

        #endregion
    }
}
