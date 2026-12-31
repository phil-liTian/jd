using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.AliPay.AliClient;
using Mc.PayCenter.SDK.AliPay.AliRequest;
using Mc.PayCenter.SDK.AliPay.AliResult;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Text;

namespace Mc.PayCenter.SDK.AliPay
{
    public static class AliNoSecPayUtil
    {
        static Log _log = new Log(nameof(AliNoSecPayUtil));

        #region V1版本免密支付

        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AliNoSecQueryResult> OrderQuery(PaymentOrder order, AliPayAccount account)
        {
            var request = AliPayDataBuilder.CreateRequest<AliNoSecQueryRequest, PaymentOrder>(order, account);
            request.Sign = AliPayDataBuilder.MakeSign(request);
            return await AliPayClient<AliNoSecQueryRequest, AliNoSecQueryResult>.ExecuteAsync(request);
        }

        /// <summary>
        /// 发起退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AliNoSecRefundResponse> Refund(RefundOrder order, AliPayAccount account)
        {
            var request = AliPayDataBuilder.CreateRequest<AliNoSecRefundRequest, RefundOrder>(order, account);
            request.Sign = AliPayDataBuilder.MakeSign(request);
            return await AliPayClient<AliNoSecRefundRequest, AliNoSecRefundResponse>.ExecuteAsync(request);
        }

        /// <summary>
        /// 发起退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AliNoSecQueryResult> RefundQuery(RefundOrder order, AliPayAccount account)
        {
            var request = AliPayDataBuilder.CreateRequest<AliNoSecRefundQueryRequest, RefundOrder>(order, account);
            request.Sign = AliPayDataBuilder.MakeSign(request);
            return await AliPayClient<AliNoSecRefundQueryRequest, AliNoSecQueryResult>.ExecuteAsync(request);
        }
        /// <summary>
        /// 免密支付
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="outParkingId"></param>
        /// <param name="parkingId"></param>
        /// <param name="carNumber"></param>
        /// <returns></returns>
        public static async Task<Tuple<AliNoSecResponse, string>> Pay(PaymentOrder order, AliPayAccount account, string carNumber, string outParkingId, string parkingId)
        {
            var requestInfo = "";
            try
            {
                var request = AliPayDataBuilder.CreateRequest<AliNoSecPayRequest, PaymentOrder>(order, account);
                request.BizContent.CarNumber = carNumber;
                request.BizContent.OutParkingId = outParkingId;
                request.BizContent.ParkingId = parkingId;
                request.BizContent.PromoParams = new PromoParams { ParkingId = parkingId };
                request.BizContent.Subject += "," + carNumber;
                requestInfo = JsonConvert.SerializeObject(request);
                //request.SignType = "RSA2";
                request.Sign = AliPayDataBuilder.MakeSign(request/*, signType: "RSA2"*/);

                AliNoSecResponse response;
                //if (ConfigContainer.Instance.Enviroment == "0")
                //    response = await AliPayClient<AliNoSecPayRequest, AliNoSecResponse>.ExecuteTestAsync(request);
                response = await AliPayClient<AliNoSecPayRequest, AliNoSecResponse>.ExecuteAsync(request);
                return new Tuple<AliNoSecResponse, string>(response, requestInfo);
            }
            catch (Exception ex)
            {
                return new Tuple<AliNoSecResponse, string>(new AliNoSecResponse()
                {
                    Msg = ex.ToString()
                }, requestInfo);
            }
        }

        public static async Task<Tuple<AliNoSecAgreementQueryResponse, string>> AgreementQuery(PaymentOrder order, AliPayAccount account, string carNumber)
        {
            var requestInfo = "";
            try
            {
                var request = AliPayDataBuilder.CreateRequest<AliNoSecAgreementQueryRequest, PaymentOrder>(order, account);
                request.BizContent.CarNumber = carNumber;
                requestInfo = JsonConvert.SerializeObject(request);
                request.Sign = AliPayDataBuilder.MakeSign(request);
                AliNoSecAgreementQueryResponse response;
                //if (ConfigContainer.Instance.Enviroment == "0")
                //    response = await AliPayClient<AliNoSecAgreementQueryRequest, AliNoSecAgreementQueryResponse>.ExecuteTestAsync(request);
                response = await AliPayClient<AliNoSecAgreementQueryRequest, AliNoSecAgreementQueryResponse>.ExecuteAsync(request);
                return new Tuple<AliNoSecAgreementQueryResponse, string>(response, requestInfo);
            }
            catch (Exception ex)
            {
                return new Tuple<AliNoSecAgreementQueryResponse, string>(new AliNoSecAgreementQueryResponse()
                {
                    Msg = ex.ToString()
                }, requestInfo);
            }

        }

        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="publicKey"></param>
        /// <returns></returns>
        public static bool ValidateSign(string notify, string publicKey)
        {
            return AliPayDataBuilder.ValidateSign(notify, publicKey);
        }

        #endregion

        #region V2版本支付宝免密支付
        /// <summary>
        /// 免密支付V2版本
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="parkingExtend"></param>
        /// <returns></returns>
        public static async Task<AliNoSecV2UnifiedResponse> NosecPayV2(PaymentOrder order, AliPayAccount account, ParkingExtend parkingExtend)
        {
            AliNoSecV2UnifiedResponse result = new AliNoSecV2UnifiedResponse()
            {
                RequestInfo = "",
                ResponseInfo = "",
                UnifiedResult = new Protocol.AliNoSecResult()
            };

            var response = new Protocol.AliNoSecResult()
            {
                Success = false,
                PayOrderId = order.Id
            };


            //返回报文
            string responseInfo = "";
            //请求报文
            string requestInfo = "";
            var i = 0;
            var logSb = new StringBuilder();
            do
            {
                i++;
                logSb.AppendLine($"第{i}次支付宝免密支付调用开始,支付单号：{order.Id},订单号：{order.OrderNo}");
                responseInfo = "";
                requestInfo = "";

                try
                {
                    var request = AliPayDataBuilder.CreateRequest<AliNoSecV2PayRequest, PaymentOrder>(order, account);
                    request.BizContent.ParkingId = parkingExtend.ParkingId;
                    request.BizContent.PlateNo = parkingExtend.CarNumber;
                    request.BizContent.PlateColor = parkingExtend.PlateColorType.Description();
                    request.BizContent.SerialNo = parkingExtend.AliSerialNo;
                    request.BizContent.InTime = parkingExtend.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
                    request.BizContent.OutTime = parkingExtend.EndTime.ToString("yyyy-MM-dd HH:mm:ss");

                    request.BizContent.Subject += "," + parkingExtend.CarNumber;

                    //request.SignType = "RSA2";
                    request.Sign = AliPayDataBuilder.MakeSign(request, false, signType: "RSA2");
                    requestInfo = JsonConvert.SerializeObject(request);

                    AliNoSecV2PayResponse payResult;
                    payResult = await AliPayClient<AliNoSecV2PayRequest, AliNoSecV2PayResponse>.ExecuteAsync(request, "RSA2");
                    responseInfo = JsonConvert.SerializeObject(payResult);
                    logSb.AppendLine($"下单响应:{responseInfo}");

                    if (payResult.Code == "10000")
                    {
                        response.Success = true;
                        break;
                    }
                    //系统错误时需要重新请求一次
                    if (payResult.Code == "SYSTEM_ERROR")
                        continue;
                    //其它响应作失败处理
                    response.ErrCode = payResult.Code;
                    response.Msg = payResult.BizMsg ?? payResult.SubMsg;
                    break;
                }
                catch (Exception ex)
                {
                    logSb.AppendLine($"下单异常:{ex}");
                }

            } while (i < 2);
            _log.Info(logSb.ToString());

            result.ResponseInfo = responseInfo;
            result.RequestInfo = requestInfo;
            result.UnifiedResult = response;
            return result;

        }
        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<Tuple<AliNoSecV2QueryResult, string>> OrderQueryV2(PaymentOrder order, AliPayAccount account, ParkingExtend extend)
        {
            var request = AliPayDataBuilder.CreateRequest<AliNoSecV2QueryRequest, PaymentOrder>(order, account);
            request.BizContent.PlateColor = extend.PlateColorType.Description();
            request.BizContent.PlateNo = extend.CarNumber;

            request.Sign = AliPayDataBuilder.MakeSign(request, false, signType: "RSA2");
            var payResult = await AliPayClient<AliNoSecV2QueryRequest, AliNoSecV2QueryResult>.ExecuteAsync(request, "RSA2");
            return new Tuple<AliNoSecV2QueryResult, string>(payResult, JsonConvert.SerializeObject(request));
        }

        /// <summary>
        /// 发起退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AliNoSecV2CancelResponse> RefundV2(RefundOrder order, AliPayAccount account, ParkingExtend extend)
        {
            var request = AliPayDataBuilder.CreateRequest<AliNoSecV2CancelRequest, RefundOrder>(order, account);

            request.BizContent.ParkingId = extend.ParkingId;
            request.BizContent.PlateNo = extend.CarNumber;
            request.BizContent.PlateColor = extend.PlateColorType.Description();
            request.BizContent.SerialNo = extend.AliSerialNo;
            request.BizContent.InTime = extend.StartTime.ToString("yyyy-MM-dd HH:mm:ss");
            request.BizContent.OutTime = extend.EndTime.ToString("yyyy-MM-dd HH:mm:ss");
            request.Sign = AliPayDataBuilder.MakeSign(request, false, signType: "RSA2");
            return await AliPayClient<AliNoSecV2CancelRequest, AliNoSecV2CancelResponse>.ExecuteAsync(request, "RSA2");
        }
        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<AliNoSecV2QueryResult> RefundQueryV2(RefundOrder order, AliPayAccount account, ParkingExtend extend)
        {
            var request = AliPayDataBuilder.CreateRequest<AliNoSecV2CancelQueryRequest, RefundOrder>(order, account);
            request.BizContent.PlateColor = extend.PlateColorType.Description();
            request.BizContent.PlateNo = extend.CarNumber;
            request.Sign = AliPayDataBuilder.MakeSign(request, false, signType: "RSA2");
            return await AliPayClient<AliNoSecV2CancelQueryRequest, AliNoSecV2QueryResult>.ExecuteAsync(request, "RSA2");
        }

        #endregion
    }
}
