using Mc.Mobile.API.Util.Controllers;
using Mc.PayCenter.ClientApp.API.ContractModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System.Net;
using System.Text;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{

    public class BaseCallBackController : BasicApiController
    {
        Log _log;
          private readonly PayApplication app;

        public BaseCallBackController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            app = ObjectFactory.GetInstance<PayApplication>(_services);
            _log = new Log(nameof(BaseCallBackController));
        }

        protected async Task<string> CallBack(PayChannel channel)
        {
            //try
            //{
            //var buffer = await Request.Content.ReadAsByteArrayAsync();

            //TODO 临时处理，为了兼容威富通回调参数乱码的问题
            string str = string.Empty;
            if (channel == PayChannel.WftWx)
            {
                //var readStream = await Request.Content.ReadAsStreamAsync();
                Request.Body.Seek(0, 0);
                var readStream = Request.Body;
                using (var sr = new StreamReader(readStream))
                {
                    str = await sr.ReadToEndAsync();
                }
            }
            else if (channel == PayChannel.CCBWxMinPay)
            {
                //.RequestUri.Query.Substring(1);

                str = Request.QueryString.Value?.Substring(1) ?? string.Empty;
            }
            else
            {
                try
                {
                    Request.Body.Seek(0, 0);
                    var readStream = Request.Body;
                    using (var sr = new StreamReader(readStream))
                    {
                        str = await sr.ReadToEndAsync();
                    }
                }
                catch (Exception ex)
                {
                    _log.Info($"{channel}支付回调获取通知异常:{ex.Message}");
                }
            }

            string headers = JsonConvert.SerializeObject(Request.Headers);
            _log.Info($"{channel}headers:{headers}");

            _log.Info($"{channel}支付回调字符串:{str}");
            var request = new CallBackRequestModel
            {
                Channel = (int)channel,
                NotifyStr = str,
            };
            var result = await app.PayCallBack(request);
            _log.Info($"返回给第三方字符串:{result.Code},{result.Data},{result.Message}");
            if (result.Code == 1)
                return result.Data;
            _log.Info($"回调失败:{result.Message}");
            if (channel != PayChannel.UnionPay)
            {
                return "fail";
            }
            throw new Exception("fail");
            //}
            //catch (Exception ex)
            //{
            //    _log.Error(ex);
            //    return "fail";
            //}

        }

        protected async Task<string> CallBack(PayChannel channel, string orderId)
        {
            //try
            //{
            //var buffer = await Request.Content.ReadAsByteArrayAsync();

            //TODO 临时处理，为了兼容威富通回调参数乱码的问题
            string str = string.Empty;
            if (channel == PayChannel.WftWx)
            {
                Request.Body.Seek(0, 0);
                var readStream = Request.Body;
                using (var sr = new StreamReader(readStream))
                {
                    str = await sr.ReadToEndAsync();
                }
            }
            else
            {
                //Request.Body.Seek(0, 0);
                //var readStream = Request.Body;
                //using (var sr = new StreamReader(readStream))
                //{
                //    str = await sr.ReadToEndAsync();
                //}

                try
                {
                    Request.EnableBuffering();
                    if (Request.Body.CanSeek)
                    {
                        Request.Body.Position = 0;
                        using (var stream = new MemoryStream())
                        {
                            Request.BodyReader.CopyToAsync(stream).Wait();
                            stream.Position = 0;
                            using (var reader = new StreamReader(stream, Encoding.UTF8))
                            {
                                str = reader.ReadToEnd();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _log.Info($"{channel}支付回调获取通知异常:{ex.Message}");
                }
            }

            _log.Info($"{channel}支付回调字符串:{str}");
            var request = new CallBackRequestModel
            {
                Channel = (int)channel,
                NotifyStr = orderId + "@@" + str,
            };
            var result = await app.PayCallBack(request);
            _log.Info($"返回给第三方字符串:{result.Code},{result.Data},{result.Message}");
            if (result.Code == 1)
                return result.Data;
            _log.Info($"回调失败:{result.Message}");
            if (channel != PayChannel.UnionPay)
            {
                return "fail";
            }
            throw new Exception("fail");
            //}
            //catch (Exception ex)
            //{
            //    _log.Error(ex);
            //    return "fail";
            //}

        }

        /// <summary>
        ///支付回调添加订单号以及支付账号版本
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="orderId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        protected async Task<string> CallBack(PayChannel channel, string orderId,string version)
        {
            string str = string.Empty;
            Request.Body.Seek(0, 0);
            var readStream = Request.Body;
            using (var sr = new StreamReader(readStream))
            {
                str = await sr.ReadToEndAsync();
            }

            _log.Info($"{channel}支付回调字符串:{str}");
            var request = new CallBackRequestModel
            {
                Channel = (int)channel,
                NotifyStr = orderId + "##" + version + "##" + str,
            };
            var result = await app.PayCallBack(request);
            _log.Info($"返回给第三方字符串:{result.Code},{result.Data},{result.Message}");
            if (result.Code == 1)
                return result.Data;
            _log.Info($"回调失败:{result.Message}");
            throw new Exception("fail");
        }

        /// <summary>
        /// 支付回调添加通知报文，订单号以及支付账号版本
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="notify"></param>
        /// <param name="orderId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        protected async Task<string> CallBackWithNotifyIdAndVersion(PayChannel channel, string notify, string orderId, string version)
        {
            _log.Info($"{channel}支付回调字符串:{notify}");
            var request = new CallBackRequestModel
            {
                Channel = (int)channel,
                NotifyStr = orderId + "##" + version + "##" + notify,
            };
            var result = await app.PayCallBack(request);
            _log.Info($"返回给第三方字符串:{result.Code},{result.Data},{result.Message}");
            if (result.Code == 1)
                return result.Data;
            _log.Info($"回调失败:{result.Message}");
            throw new Exception("fail");
        }



        protected IActionResult GetResponse(string result, string contentType)
        {
            return Content(result, contentType, Encoding.UTF8);
        }
        protected async Task<string> RefundCallBack(PayChannel channel)
        {
            try
            {
                //var buffer = await Request.Content.ReadAsByteArrayAsync();
                string str = string.Empty;
                Request.Body.Seek(0, 0);
                var readStream = Request.Body;
                using (var sr = new StreamReader(readStream))
                {
                    str = await sr.ReadToEndAsync();
                }
                _log.Info($"{channel}支付回调字符串:{str}");
                var request = new CallBackRequestModel
                {
                    Channel = (int)channel,
                    NotifyStr = str,
                };
                var result = await app.RefundCallBack(request);
                _log.Info($"返回给第三方字符串:{result}");
                return result;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return "fail";
            }

        }

        protected async Task<string> RefundCallBack(PayChannel channel, string orderId)
        {
            try
            {
                //var buffer = await Request.Content.ReadAsByteArrayAsync();
                string str = string.Empty;
                Request.Body.Seek(0, 0);
                var readStream = Request.Body;
                using (var sr = new StreamReader(readStream))
                {
                    str = await sr.ReadToEndAsync();
                }
                _log.Info($"{channel}支付回调字符串:{str}");
                var request = new CallBackRequestModel
                {
                    Channel = (int)channel,
                    NotifyStr = orderId + "@@" + str,
                };
                var result = await app.RefundCallBack(request);
                _log.Info($"返回给第三方字符串:{result}");
                return result;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return "fail";
            }

        }

        protected async Task<string> ConsumeCallBack(PayChannel channel)
        {
            try
            {
                //var str = await Request.Content.ReadAsStringAsync();
                string str = string.Empty;
                Request.Body.Seek(0, 0);
                var readStream = Request.Body;
                using (var sr = new StreamReader(readStream))
                {
                    str = await sr.ReadToEndAsync();
                }
                _log.Info($"微信商圈消费回调字符串:{str}");
                var request = new WxTradeCallBackRequest
                {
                    NotifyStr = str,
                    //NonceStr = nonceList.FirstOrDefault()??"",
                    //TimestampStr= timestampList.FirstOrDefault()??"",
                    //SignStr= signList.FirstOrDefault()??""
                };
                var result = await app.ConsumeCallBack(request);
                var response = Newtonsoft.Json.JsonConvert.SerializeObject(result);
                _log.Info($"微信商圈消费返回给第三方字符串:{response}");
                return response;
            }
            catch (Exception ex)
            {
                var result = new OffLineContract.Response.WxOffLineResponse();
                var response = Newtonsoft.Json.JsonConvert.SerializeObject(result);
                _log.Error("微信商圈通知异常:" + ex);
                return response;
            }
        }

    }
}
