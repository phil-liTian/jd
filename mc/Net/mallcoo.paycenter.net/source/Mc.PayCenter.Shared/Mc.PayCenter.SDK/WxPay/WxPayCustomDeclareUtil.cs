using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.WxPay.WxClient;
using Mc.PayCenter.SDK.WxPay.WxRequest;
using Mc.PayCenter.SDK.WxPay.WxResult;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.PayCenter.SDK.WxPay
{
    /// <summary>
    ///微信支付的相关海关接口
    /// </summary>
    public class WxPayCustomDeclareUtil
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
        public static async Task<WxPayInitalResult<WxPayCustomDeclareOrderResult>> CustomDeclareOrder(CustomDeclareOrder customDeclareOrder, WxPayAccount account) 
        {
            var data = new WxPayCustomDeclareOrderRequest(customDeclareOrder, account);
            return await WxPayClient<WxPayCustomDeclareOrderRequest, WxPayCustomDeclareOrderResult>.ExcuteWithInitalRequestAsync(data, customDeclareOrderUrl);
        }

        /// <summary>
        /// 查询报关状态
        /// </summary>
        /// <returns></returns>
        public static async Task<WxPayCustomDeclareQueryResult> CustomDeclareQuery(CustomDeclareOrder customDeclareOrder, WxPayAccount account) 
        {
            var data = new WxPayCustomDeclareQueryRequest(customDeclareOrder, account);
            var result= await WxPayClient<WxPayCustomDeclareQueryRequest, WxPayCustomDeclareQueryResult>.ExcuteWithStringAsync(data, customDeclareQueryUrl);

            var queryDict = ConvertXmlToDic(result);
            return GetWxPayCustomDeclareQueryResult(queryDict);
        }



        /// <summary>
        /// xml转换字典
        /// </summary>
        /// <param name="xmlContent"></param>
        /// <returns></returns>
        private static SortedDictionary<string, string> ConvertXmlToDic(string xmlContent)
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.XmlResolver = null;
            xmlDoc.LoadXml(xmlContent);
            var root = xmlDoc.FirstChild;
            var nodes = root.ChildNodes;

            var elms = nodes.Cast<XmlElement>().ToList();
            var dic = new SortedDictionary<string, string>();
            foreach (var elm in elms)
            {
                dic.Add(elm.Name, elm.InnerText);
            }
            return dic;
        }


        private static WxPayCustomDeclareQueryResult GetWxPayCustomDeclareQueryResult(SortedDictionary<string, string> dic)
        {
            var result = new WxPayCustomDeclareQueryResult() { 
            CustomDeclarSubOrders=new List<WxCustomDeclarSubOrder>()
            };
            string count=GetDicDefaultValue(dic,"count");
            result.count = int.Parse(count);

            result.transaction_id = dic["transaction_id"];
            result.transaction_id = dic[nameof(WxPayCustomDeclareQueryResult.transaction_id)];
            result.Sign = dic["sign"];
            result.ReturnCode = dic["return_code"];
            result.ReturnMsg = dic["return_msg"];
            result.ResultCode = dic["result_code"];
            result.ErrCode = dic["err_code"];
            result.ErrCodeDes = dic["err_code_des"];
            result.AppId = dic["appid"];
            result.MchId = dic["mch_id"];

            WxCustomDeclarSubOrder subOrder = null;
            for (int i = 0; i < result.count; i++)
            {
                subOrder = new WxCustomDeclarSubOrder();
                subOrder.sub_order_no = GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.sub_order_no) + "_" + i); 
                subOrder.sub_order_id = GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.sub_order_id) + "_" + i);
                subOrder.mch_customs_no = GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.mch_customs_no) + "_" + i);
                subOrder.customs = GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.customs) + "_" + i);
                subOrder.duty = int.Parse(GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.duty) + "_" + i, true));
                subOrder.fee_type = GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.customs) + "_" + i);
                subOrder.order_fee = int.Parse(GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.order_fee) + "_" + i, true));
                subOrder.transport_fee = int.Parse(GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.transport_fee) + "_" + i, true));
                subOrder.product_fee = int.Parse(GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.product_fee) + "_" + i, true));
                subOrder.state = GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.state) + "_" + i);
                subOrder.explanation = GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.explanation) + "_" + i);
                subOrder.modify_time = GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.modify_time) + "_" + i);
                subOrder.cert_check_result = GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.cert_check_result) + "_" + i);
                subOrder.verify_department = GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.verify_department) + "_" + i);
                subOrder.verify_department_trade_id = GetDicDefaultValue(dic, nameof(WxCustomDeclarSubOrder.verify_department_trade_id) + "_" + i);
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
