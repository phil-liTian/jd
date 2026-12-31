using Dop.Api.AfterSaleDetail.Data;
using Dop.Api.AfterSaleDetail.Param;
using Dop.Api.OrderBatchDecrypt.Data;
using Dop.Api.OrderBatchDecrypt.Param;
using Dop.Api.OrderLogisticsAdd.Data;
using Dop.Api.OrderLogisticsAdd.Param;
using Dop.Api.OrderOrderDetail.Data;
using Dop.Api.OrderOrderDetail.Param;
using Dop.Api.TokenCreate.Data;
using Dop.Api.TokenCreate.Param;
using Dop.Api.TokenRefresh.Data;
using Dop.Api.TokenRefresh.Param;
using ShoppingMall.ThirdParty.Service.Impl.DouDian;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.DouDian
{
    /// <summary>
    /// 抖店http接口调用相关service
    /// </summary>
    public class DouDianHttpService
    {
        #region GetInstance
        private static Lazy<DouDianHttpService> lazy = new Lazy<DouDianHttpService>(() => { return new DouDianHttpService(); });
        public static DouDianHttpService GetInstance => lazy.Value;
        private DouDianHttpService() { }
        #endregion


        /// <summary>
        /// 生成Token
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="dyShopId"></param>
        /// <returns></returns>
        public async Task<BaseDouYinResponse<TokenCreateData>> CreateToken(long mallID, long dyShopId)
        {
            TokenCreateParam request = new TokenCreateParam()
            {
                Code = "",
                GrantType = "authorization_self",
                ShopId = dyShopId.ToString()
            };

            return await DouDianHttpUtil.Execute<TokenCreateParam, TokenCreateData>(request, mallID, DouDianApiUrl.TOKEN_CREATE_URL, "生成Token", dyShopId.ToString());
        }

        /// <summary>
        /// 刷新Token
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="refreshToken"></param>
        /// <returns></returns>
        public async Task<BaseDouYinResponse<TokenRefreshData>> RefreshToken(long mallID, string refreshToken)
        {
            TokenRefreshParam request = new TokenRefreshParam()
            {
                GrantType = "refresh_token",
                RefreshToken = refreshToken
            };

            return await DouDianHttpUtil.Execute<TokenRefreshParam, TokenRefreshData>(request, mallID, DouDianApiUrl.TOKEN_REFRESH_URL, "刷新Token", refreshToken);
        }



        /// <summary>
        /// 查询指定订单详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pid">父订单ID</param>
        /// <returns></returns>
        public async Task<BaseDouYinResponse<OrderOrderDetailData>> OrderDetail(long mallID, long pid)
        {
            OrderOrderDetailParam param = new OrderOrderDetailParam()
            {
                ShopOrderId = pid.ToString()
            };

            return await DouDianHttpUtil.Execute<OrderOrderDetailParam, OrderOrderDetailData>(param, mallID, DouDianApiUrl.ORDER_ORDER_DETAIL, "获取指定订单详情", pid.ToString());
        }

        /// <summary>
        /// 批量解密
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cipherInfoList"></param>
        /// <returns></returns>
        public async Task<BaseDouYinResponse<OrderBatchDecryptData>> OrderBatchDecrypt(long mallID, List<CipherInfosItem> cipherInfoList)
        {
            var param = new OrderBatchDecryptParam();
            param.CipherInfos = cipherInfoList;

            return await DouDianHttpUtil.Execute<OrderBatchDecryptParam, OrderBatchDecryptData>(param, mallID, DouDianApiUrl.ORDER_BATCHDECRYPT, "批量解密", cipherInfoList.First().AuthId);
        }

        /// <summary>
        /// 订单发货
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<BaseDouYinResponse<OrderLogisticsAddData>> OrderLogisticsAdd(long mallID, OrderLogisticsAddParam param)
        {
            //是否拒绝退款申请（true表示拒绝退款，并继续发货；不传或为false表示有退款需要处理，拒绝发货），is_refund_reject和is_reject_refund随机使用一个即可
            param.IsRefundReject = true;

            return await DouDianHttpUtil.Execute<OrderLogisticsAddParam, OrderLogisticsAddData>(param, mallID, DouDianApiUrl.ORDER_LOGISTICSADD, "订单发货", param.OrderId);
        }


        /// <summary>
        /// 提供给商家获取售后单详情信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="after_sale_id"></param>
        /// <returns></returns>
        public async Task<BaseDouYinResponse<AfterSaleDetailData>> AfterSaleDetail(long mallID, string afterSaleId)
        {
            AfterSaleDetailParam param = new AfterSaleDetailParam()
            {
                AfterSaleId = afterSaleId,
                NeedOperationRecord = false
            };

            return await DouDianHttpUtil.Execute<AfterSaleDetailParam, AfterSaleDetailData>(param, mallID, DouDianApiUrl.AFTERSALE_DETAIL, "获取指定售后单详情", afterSaleId);
        }

    }
}
