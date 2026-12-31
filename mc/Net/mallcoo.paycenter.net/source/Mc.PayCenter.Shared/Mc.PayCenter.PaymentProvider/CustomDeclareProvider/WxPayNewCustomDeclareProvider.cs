using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.CustomDeclare;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.SDK.WxPayNew;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.CustomDeclareProvider
{

    [DependencyIoc(typeof(ICustomDeclareProvider), (int)PayChannel.WxPayNew)]
    public class WxPayNewCustomDeclareProvider : BaseCustomDeclareProvider<WxPayNewAccount>
    {

        public WxPayNewCustomDeclareProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Util.Log(nameof(WxPayNewCustomDeclareProvider)),_services)
        {

        }

        /// <summary>
        /// 报关查询
        /// </summary>
        /// <param name="customDeclareOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<CustomDeclareQueryResult> DoCustomDeclareQuery(CustomDeclareOrder customDeclareOrder, PaymentOrder paymentOrder)
        {
            var account = await this.GetAccount(customDeclareOrder.MallId, customDeclareOrder.Channel);
            var result = new CustomDeclareQueryResult()
            {
                Status = CommonResultState.Waiting,
                CustomDeclarSubOrders = new List<CustomDeclarSubOrder>()
            };
            //查询报关
            var response = await WxPayNewCustomsUtil.CustomDeclareQuery(customDeclareOrder, account);
            if (response.return_code.Equals("SUCCESS"))
            {
                if (response.result_code.Equals("SUCCESS"))
                {
                    if (response.CustomDeclarSubOrders != null && response.CustomDeclarSubOrders.Count > 0)
                    {
                        var subCustomDeclarResult = response.CustomDeclarSubOrders.Where(p => p.sub_order_no == customDeclareOrder.CustomDeclareOrderNo).FirstOrDefault();
                        var subOrder = new CustomDeclarSubOrder();
                        subOrder.State = subCustomDeclarResult.state;

                        if (subCustomDeclarResult.state == "SUCCESS")
                        {
                            result.Status = CommonResultState.Success;
                        }
                        else if (subCustomDeclarResult.state == "FAIL")
                        {
                            result.Status = CommonResultState.Failed;
                            subOrder.Explanation = subCustomDeclarResult?.explanation;
                        }
                        else if (subCustomDeclarResult.state == "EXCEPT")
                        {
                            subOrder.Explanation = subCustomDeclarResult?.explanation;
                        }
                        if (string.IsNullOrEmpty(subCustomDeclarResult.modify_time))
                        {
                            try
                            {
                                DateTime modifyTime = DateTime.ParseExact(subCustomDeclarResult.modify_time, "yyyyMMddhhmmss", System.Globalization.CultureInfo.CurrentCulture);
                                subOrder.ModifyTime = modifyTime.ToString("yyyy-MM-dd HH:mm:ss");
                            }
                            catch (Exception ex)
                            {
                                subOrder.ModifyTime = "";
                            }
                        }
                        subOrder.CertCheckResultState = GetCertCheckResultState(subCustomDeclarResult?.cert_check_result);
                        subOrder.VerifyDepartment = subCustomDeclarResult?.verify_department;
                        subOrder.VerifyDepartmentTradeId = subCustomDeclarResult?.verify_department_trade_id;
                        result.CustomDeclarSubOrders.Add(subOrder);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 报关
        /// </summary>
        /// <param name="customDeclareOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<CustomDeclareOrderResult> DoOrderCustomDeclare(CustomDeclareOrder customDeclareOrder, PaymentOrder paymentOrder)
        {
            var result = new CustomDeclareOrderResult()
            {
                Status = CommonResultState.Waiting,
            };

            var account = await this.GetAccount(customDeclareOrder.MallId, customDeclareOrder.Channel);

            //查询报关
            var initalResponse = await WxPayNewCustomsUtil.CustomDeclareOrder(customDeclareOrder, account);

            //记录结果
            result.ResponseInfo = initalResponse.ResponseInfo;
            result.RequestInfo = initalResponse.RequestInfo;

            if (initalResponse.RspData.return_code.Equals("SUCCESS"))
            {
                if ("SUCCESS".Equals(initalResponse.RspData.result_code))
                {
                    result.VerifyDepartmentTradeId = initalResponse.RspData.verify_department_trade_id;
                    //验核机构
                    if (initalResponse.RspData.verify_department == "UNIONPAY")
                    {
                        result.VerifyDepartment = VerifyDepartmentType.UNIONPAY;
                    }
                    else if (initalResponse.RspData.verify_department == "NETSUNION")
                    {
                        result.VerifyDepartment = VerifyDepartmentType.NETSUNION;
                    }
                    else
                    {
                        result.VerifyDepartment = VerifyDepartmentType.OTHERS;
                    }

                    //订购人和支付人身份信息校验结果
                    if (initalResponse.RspData.cert_check_result == "UNCHECKED")
                    {
                        result.CertCheckResultState = CertCheckResultState.UNCHECKED;
                    }
                    else if (initalResponse.RspData.cert_check_result == "SAME")
                    {
                        result.CertCheckResultState = CertCheckResultState.SAME;
                    }
                    else if (initalResponse.RspData.cert_check_result == "DIFFERENT")
                    {
                        result.CertCheckResultState = CertCheckResultState.DIFFERENT;
                    }

                    //报关结果
                    if (initalResponse.RspData.state == "SUBMITTED" || initalResponse.RspData.state == "PROCESSING" || initalResponse.RspData.state == "SUCCESS"
                        || initalResponse.RspData.state == "UNDECLARED")
                    {
                        result.Status = CommonResultState.Success;
                        result.ChannelCustomDeclareOrderId = initalResponse.RspData.sub_order_id;
                    }
                    else if (initalResponse.RspData.state == "FAIL")
                    {
                        result.Status = CommonResultState.Failed;
                    }
                }
            }
            else
            {
                result.Status = CommonResultState.Failed;
            }
            result.ResultCode = initalResponse.RspData?.result_code ?? initalResponse.RspData.return_code;
            result.ResultMsg = initalResponse.RspData?.err_code_des ?? initalResponse.RspData.return_msg;
            return result;
        }


        /// <summary>
        /// 获取身份校验状态
        /// </summary>
        /// <param name="certCheckResult"></param>
        /// <returns></returns>
        private CertCheckResultState GetCertCheckResultState(string certCheckResult)
        {
            CertCheckResultState state = CertCheckResultState.None;
            try
            {
                state = (CertCheckResultState)System.Enum.Parse(typeof(CertCheckResultState), certCheckResult);
            }
            catch { }
            return state;
        }
    }
}
