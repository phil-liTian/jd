using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.WxPayNew.WxClient;
using Mc.PayCenter.SDK.WxPayNew.WxRequest.CustomDeclare;
using Mc.PayCenter.SDK.WxPayNew.WxResult;
using Mc.PayCenter.SDK.WxPayNew.WxResult.CustomDeclare;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPayNew
{
    /// <summary>
    ///微信支付的相关海关接口
    /// </summary>
    public class WxPayNewCustomsUtil
    {
        /// <summary>
        /// 订单附加信息提交接口
        /// </summary>
        private const string customDeclareOrderUrl = "https://api.mch.weixin.qq.com/cgi-bin/mch/customs/customdeclareorder";
        /// <summary>
        /// 订单附加信息查询接口
        /// </summary>
        private const string customDeclareQueryUrl = "https://api.mch.weixin.qq.com/cgi-bin/mch/customs/customdeclarequery";

        /// <summary>
        /// 订单附加信息，传递相关报关信息
        /// </summary>
        /// <returns></returns>
        public static async Task<WxPayV2InitalResult<WxPayNewCustomDeclareOrderResult>> CustomDeclareOrder(CustomDeclareOrder customDeclareOrder, WxPayNewAccount account) 
        {
            
            var data = new WxPayNewCustomDeclareOrderRequest(customDeclareOrder, account);

            return await WxPayV2Client.ExcuteWithInitalRequestAsync<WxPayNewCustomDeclareOrderRequest, WxPayNewCustomDeclareOrderResult>(data, customDeclareOrderUrl);
        }

        /// <summary>
        /// 查询报关状态
        /// </summary>
        /// <returns></returns>
        public static async Task<WxPayNewCustomDeclareQueryResult> CustomDeclareQuery(CustomDeclareOrder customDeclareOrder, WxPayNewAccount account) 
        {
            var data = new WxPayNewCustomDeclareQueryRequest(customDeclareOrder, account);
            var result= await WxPayV2Client.ExcuteWithStringAsync(data, customDeclareQueryUrl);

            var queryDict = WxPayV2DataBuilder.ConvertXmlToDic(result);
            return GetWxPayCustomDeclareQueryResult(queryDict);
        }

        private static WxPayNewCustomDeclareQueryResult GetWxPayCustomDeclareQueryResult(SortedDictionary<string, string> dic)
        {
            var result = new WxPayNewCustomDeclareQueryResult() { 
            CustomDeclarSubOrders=new List<WxPayNewCustomDeclarSubOrder>()
            };
            string count=GetDicDefaultValue(dic,"count");
            result.count = int.Parse(count);

            result.transaction_id = dic["transaction_id"];
            result.transaction_id = dic[nameof(WxPayNewCustomDeclareQueryResult.transaction_id)];
            result.sign = dic["sign"];
            result.return_code = dic["return_code"];
            result.return_msg = dic["return_msg"];
            result.result_code = dic["result_code"];
            result.err_code = dic["err_code"];
            result.err_code_des = dic["err_code_des"];
            result.appid = dic["appid"];
            result.mch_id = dic["mch_id"];

            WxPayNewCustomDeclarSubOrder subOrder = null;
            for (int i = 0; i < result.count; i++)
            {
                subOrder = new WxPayNewCustomDeclarSubOrder();
                subOrder.sub_order_no = GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.sub_order_no) + "_" + i); 
                subOrder.sub_order_id = GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.sub_order_id) + "_" + i);
                subOrder.mch_customs_no = GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.mch_customs_no) + "_" + i);
                subOrder.customs = GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.customs) + "_" + i);
                subOrder.duty = int.Parse(GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.duty) + "_" + i, true));
                subOrder.fee_type = GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.customs) + "_" + i);
                subOrder.order_fee = int.Parse(GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.order_fee) + "_" + i, true));
                subOrder.transport_fee = int.Parse(GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.transport_fee) + "_" + i, true));
                subOrder.product_fee = int.Parse(GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.product_fee) + "_" + i, true));
                subOrder.state = GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.state) + "_" + i);
                subOrder.explanation = GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.explanation) + "_" + i);
                subOrder.modify_time = GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.modify_time) + "_" + i);
                subOrder.cert_check_result = GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.cert_check_result) + "_" + i);
                subOrder.verify_department = GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.verify_department) + "_" + i);
                subOrder.verify_department_trade_id = GetDicDefaultValue(dic, nameof(WxPayNewCustomDeclarSubOrder.verify_department_trade_id) + "_" + i);
                result.CustomDeclarSubOrders.Add(subOrder);
            }
            return result;
        }

        


        /// <summary>
        /// 获取字典默认值
        /// </summary>
        /// <param name="dic"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private static string GetDicDefaultValue(SortedDictionary<string, string> dic,string key,bool isNumber=false)
        {
            string value = "";
            dic.TryGetValue(key, out value);
            if (isNumber)
            {
                int numberValue = 0;
                if (int.TryParse(value, out numberValue))
                {
                    return value;
                }
                else
                {
                    return "0";
                }
            }
            return value;
        }
    }
}
