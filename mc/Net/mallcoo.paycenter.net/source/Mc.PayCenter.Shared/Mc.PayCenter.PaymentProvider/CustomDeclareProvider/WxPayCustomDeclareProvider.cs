using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.CustomDeclare;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.SDK.WxPay;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.CustomDeclareProvider
{


    /// <summary>
    /// 微信报关相关能力
    /// </summary>
    [DependencyIoc(typeof(ICustomDeclareProvider), (int)PayChannel.WxMin)]
    public class WxPayCustomDeclareProvider : BaseCustomDeclareProvider<WxPayAccount>
    {

        protected readonly IPayAccountService _payAccountService;

        public WxPayCustomDeclareProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Util.Log(nameof(WxPayCustomDeclareProvider)),_services)
        {
            _payAccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);
        }



        public override async Task<CustomDeclareOrderResult> DoOrderCustomDeclare(CustomDeclareOrder customDeclareOrder, PaymentOrder paymentOrder)
        {
            //获取订单扩展表
            var orderExtend = await _orderExtendRepository.GetAsync(paymentOrder.Id);
            string _appId = orderExtend != null && !string.IsNullOrEmpty(orderExtend.AppId) ? orderExtend.AppId : "";
            //获取支付账号
            var account = await _payAccountService.GetRefundAccount<WxPayAccount>(paymentOrder.AccountId, paymentOrder.Channel, paymentOrder.PayAccountVersion, _appId);
            var result = new CustomDeclareOrderResult()
            {
                Status = CommonResultState.Waiting,
            };
            //查询报关
            var initalResponse = await WxPayCustomDeclareUtil.CustomDeclareOrder(customDeclareOrder, account);

            //记录结果
            result.ResponseInfo = initalResponse.ResponseInfo;
            result.RequestInfo = initalResponse.RequestInfo;

            if (initalResponse.RspData.ReturnCode.Equals("SUCCESS"))
            {
                if ("SUCCESS".Equals(initalResponse.RspData.ResultCode))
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
                    if (initalResponse.RspData.state == "SUBMITTED" || initalResponse.RspData.state == "PROCESSING" || initalResponse.RspData.state == "SUCCESS")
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
            result.ResultCode = initalResponse.RspData?.ResultCode ?? initalResponse.RspData.ReturnCode;
            result.ResultMsg = initalResponse.RspData?.ErrCodeDes ?? initalResponse.RspData.ReturnMsg;
            return result;
        }


        public override async Task<CustomDeclareQueryResult> DoCustomDeclareQuery(CustomDeclareOrder customDeclareOrder, PaymentOrder paymentOrder)
        {

            //获取订单扩展表
            var orderExtend = await _orderExtendRepository.GetAsync(paymentOrder.Id);
            string _appId = orderExtend != null && !string.IsNullOrEmpty(orderExtend.AppId) ? orderExtend.AppId : "";

            //获取支付账号
            var account = await _payAccountService.GetRefundAccount<WxPayAccount>(paymentOrder.AccountId, paymentOrder.Channel, paymentOrder.PayAccountVersion, _appId);
            var result = new CustomDeclareQueryResult()
            {
                Status = CommonResultState.Waiting,
                CustomDeclarSubOrders = new List<CustomDeclarSubOrder>()
            };
            //查询报关
            var response = await WxPayCustomDeclareUtil.CustomDeclareQuery(customDeclareOrder, account);
            if (response.ReturnCode.Equals("SUCCESS"))
            {
                if (response.ResultCode.Equals("SUCCESS"))
                {
                    bool isSuccess = false;
                    if (response.CustomDeclarSubOrders != null && response.CustomDeclarSubOrders.Count > 0)
                    {
                        isSuccess = true;
                        foreach (var applyResult in response.CustomDeclarSubOrders)
                        {
                            var subOrder = new CustomDeclarSubOrder();
                            subOrder.State = applyResult.state;
                            if (applyResult.state == "FAIL" || applyResult.state == "EXCEPT")
                            {
                                isSuccess = false;
                                subOrder.Explanation = applyResult?.explanation;
                            }

                            if (string.IsNullOrEmpty(applyResult.modify_time))
                            {
                                try
                                {
                                    DateTime modifyTime = DateTime.ParseExact(applyResult.modify_time, "yyyyMMddhhmmss", System.Globalization.CultureInfo.CurrentCulture);
                                    subOrder.ModifyTime = modifyTime.ToString("yyyy-MM-dd HH:mm:ss");
                                }
                                catch (Exception ex)
                                {
                                    subOrder.ModifyTime = "";
                                }
                            }
                            subOrder.CertCheckResultState = GetCertCheckResultState(applyResult?.cert_check_result);
                            subOrder.VerifyDepartment = applyResult?.verify_department;
                            subOrder.VerifyDepartmentTradeId = applyResult?.verify_department_trade_id;
                            result.CustomDeclarSubOrders.Add(subOrder);
                        }
                    }

                    if (isSuccess)
                    {
                        result.Status = CommonResultState.Success;
                    }
                    else
                    {
                        result.Status = CommonResultState.Failed;
                    }
                }
            }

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
