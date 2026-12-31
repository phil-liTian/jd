using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.Code;
using Mc.Mall.Enum.KouBeiCoupon;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.PointServiceimplement
{
    /// <summary>
    /// 优斯码拍照积分定制
    /// </summary>
    public class YSMPointService : ABSPointService
    {
        private static Dictionary<int, string> dicsales_state = new Dictionary<int, string>() {
            { 0,"预下单"},
            { 1,"销售支付中"},
            { 2,"销售完成"},
            { 3,"销售失败"},
            { 4,"已撤销"},
            { 5,"已关闭"},
            { 6,"已全部退款"},
            { 7,"挂起"},
            };
        protected override async Task<IntendParametersReturn> intendParameters(PointRequest request)
        {
            string ysm_PointKey = await key(request.MallID, "ysm_PointKey", "abc123");
            request.FN = request.FN.Decrypt3Des(ysm_PointKey);
            var consume_params = request.FN.Split('|');
            if (consume_params.Length != 2)
            {
                throw new PointException("二维码有误");
            }
            // 流水号|商户编号
            var sales_order_no = consume_params[0];
            var store_no = consume_params[1];

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "getSalesOrder",
                Args = new List<string> { sales_order_no, store_no }
            })).ConfigureAwait(false);

            if (result.Code != 1)
            {
                throw new PointException(result.Message);
            }
            Dictionary<string, string> respData = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>(result.Data);
            int sales_state = int.Parse(respData["sales_state"]);
            if (sales_state != 2)
            {
                throw new PointException($"积分失败，销售订单状态为：{dicsales_state[sales_state]}");
            }
            return new IntendParametersReturn()
            {
                amt = long.Parse(respData["integral_amount"]) / 100,
                pos_id = "",
                shopCode = respData["store_no"],
                tradeTime = CreateTradeTime(respData["success_time"]),
                transaction_id = respData["sales_order_no"],
            };
        }
    }

    /// <summary>
    /// 慧银订单
    /// </summary>
    public class HYPointService : ABSPointService
    {
        protected override async Task<IntendParametersReturn> intendParameters(PointRequest request)
        {
            var fns = request.FN.Split('_');
            var date = DateTime.ParseExact(fns[1], "yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetConsumeTradeInfo",
                Args = new List<string> { fns[0], date.ToString("yyyy-MM-dd") }
            })).ConfigureAwait(false);
            if (result.Code != 1 || result.Data == null)
            {
                throw new PointException(result.Message ?? "二维码有误，请到服务台进行人工积分");
            }
            if (!result.Data.IsSuccess)
            {
                throw new PointException(result.Data.ExceptionMessage);
            }

            var resObj = JsonConvert.DeserializeObject<HYTradeResult>(result.Data.Response);
            if (resObj == null || resObj.data == null)
            {
                // 失败
                throw new PointException(result.Message ?? "二维码有误，请到服务台进行人工积分");
            }
            if (resObj.code != 200)
            {
                throw new PointException(resObj.msg);
            }
            var amount = (double)resObj.data.amount / (double)100;
            long shopId = 0;
            long.TryParse(resObj.data.thirdSn, out shopId);
            if (shopId == 0)
            {
                // 失败
                throw new PointException("pos端商户未映射");
            }
            return new IntendParametersReturn()
            {
                amt = amount,
                pos_id = resObj.data.vsn,
                shopCode = "",
                tradeTime = resObj.data.tranTime,
                transaction_id = resObj.data.orderNo,
                shopId = shopId
            };
        }
    }




    public class HYTradeResult
    {
        public int code { get; set; }
        public string msg { get; set; }
        public HYTradeDetail data { get; set; }
    }

    public class HYTradeDetail
    {
        /// <summary>
        /// 商户号
        /// </summary>
        public string mid { get; set; }
        /// <summary>
        /// 物理终端号
        /// </summary>
        public string sn { get; set; }
        /// <summary>
        /// 款台号
        /// </summary>
        public string vsn { get; set; }
        /// <summary>
        /// 采集金额，单位分
        /// </summary>
        public int amount { get; set; }

        /// <summary>
        /// 店铺实收
        /// </summary>
        public int income { get; set; }

        /// <summary>
        /// 单号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 交易类型 C:消费，V:撤销
        /// </summary>
        public string orderType { get; set; }

        /// <summary>
        /// 采集时间
        /// </summary>
        public DateTime tranTime { get; set; }

        /// <summary>
        /// 猫酷商户ID
        /// </summary>
        public string thirdSn { get; set; }
    }
}