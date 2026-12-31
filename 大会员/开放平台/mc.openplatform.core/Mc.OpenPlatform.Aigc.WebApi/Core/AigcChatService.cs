using Newtonsoft.Json;
using System.Net;
using System.Text;
using System.Web;

namespace Mc.OpenPlatform.Aigc.WebApi.Core
{
    /// <summary>
    /// aigc 会话接口
    /// </summary>
    public class AigcChatService
    {

        #region GetInstance

        private static Lazy<AigcChatService> _instance = new Lazy<AigcChatService>(() => new AigcChatService());
        public static AigcChatService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private AigcChatService() { }

        #endregion

        private int timeOut = 90;

        private readonly string METHOD = "scenario/v2/chat";

        /// <summary>
        /// 测试用于
        /// </summary>
        private List<string> textList = new List<string>()
        {
            "您的订单（smo123kjdlfsdf）是商家商品，订单由京东快递（运单号：JDVC123981283823）负责配送，物流签收信息：您的订单已由【客户指定地点】代收，如有疑问您可以联系配送员【张华，15800401486】确认{5}",
            "如果您需要人工服务，请转{Artificial_Service_button}到人工{4}",
            "请您点击{SelectOrder_button}选择一笔订单{3}",
            "请您文明用语{1}"
        };

        /// <summary>
        /// 获取会话 - 临时测试用
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="requestBody"></param>
        /// <returns></returns>
        //public async Task ChatTest(Stream stream, GetChatRequest requestBody)
        //{
        //    using (var writer = new StreamWriter(stream))
        //    {
        //        var random = new Random();
        //        int index = random.Next(0, 4);
        //        string text = textList[index];

        //        int charLength = 0;
        //        foreach (var textSplit in text)
        //        {
        //            charLength++;

        //            ChatModel chatModel = new ChatModel()
        //            {
        //                Id = "1k2j3lkjsdlfsdf",
        //                Finish = false,
        //                Choices = new List<ChoiceModel>() {
        //                    new ChoiceModel(){
        //                     Index = 0,
        //                      FinishReason = null,
        //                       Text = textSplit.ToString()
        //                    }
        //                }
        //            };

        //            if (charLength >= text.Length)
        //            {
        //                chatModel.Finish = true;
        //                chatModel.Choices[0].FinishReason = "stop";
        //            }

        //            var res = ChatResponseUtil<ChatModel>.Success(chatModel);
        //            string encodeRes = HttpUtility.UrlEncode(JsonConvert.SerializeObject(res));
        //            writer.WriteLine(encodeRes);
        //            await writer.FlushAsync();
        //            Thread.Sleep(100);
        //        }
        //    }
        //}




        /// <summary>
        /// 获取会话
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="requestBody"></param>
        /// <returns></returns>
        //public async Task Chat(Stream stream, GetChatRequest requestBody, string traceId, long orderID = 0)
        //{
        //    try
        //    {
        //        string requestJson = JsonConvert.SerializeObject(requestBody);
        //        using (var writer = new StreamWriter(stream))
        //        {
        //            using (var httpClient = new HttpClient())
        //            {
        //                ////安全协议
        //                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
        //                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;

        //                //证书问题
        //                ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
        //                var request = new HttpRequestMessage(HttpMethod.Post, WebConfig.Service_Aigc + METHOD);

        //                this.SetLog(requestBody.MallID, requestJson, "", traceId);
        //                request.Content = new StringContent(
        //                requestJson,
        //                Encoding.UTF8,
        //                "application/json");
        //                httpClient.Timeout = TimeSpan.FromSeconds(WebConfig.Service_Aigc_Timeout);
        //                try
        //                {
        //                    StringBuilder stringBuilder = new StringBuilder();
        //                    var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
        //                    using (var stream1 = await response.Content.ReadAsStreamAsync())
        //                    {
        //                        using (var reader = new StreamReader(stream1))
        //                        {
        //                            while (!reader.EndOfStream)
        //                            {
        //                                var line = await reader.ReadLineAsync();
        //                                stringBuilder.Append(line);
        //                                writer.WriteLine(GetResponse(line, orderID));
        //                                writer.Flush();
        //                                Thread.Sleep(50);
        //                            }
        //                            if (reader.EndOfStream)
        //                            {
        //                                this.SetLog(requestBody.MallID, requestJson, stringBuilder.ToString(), traceId);
        //                            }
        //                        }
        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    var m = new ChatModel();
        //                    m.Finish = true;
        //                    m.Msg = ex.Message;
        //                    m.OrderID = orderID;
        //                    this.SetLog(requestBody.MallID, requestJson, JsonConvert.SerializeObject(m), traceId, false);
        //                    writer.WriteLine(GetUrlEncode(ChatResponseUtil<ChatModel>.Error(-1, ex.Message, m)));
        //                    writer.Flush();
        //                }

        //            }
        //        }
        //    }
        //    catch (Exception ex) { 
        //    }
        //}

        /// <summary>
        /// 获取会话
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="requestBody"></param>
        /// <returns></returns>
        public async Task Chat(Stream stream, GetChatRequest requestBody, string traceId, long orderID = 0)

        {
            string requestJson = JsonConvert.SerializeObject(requestBody);
            using (var writer = new StreamWriter(stream))
            {
                using (var httpClient = new HttpClient())
                {
                    //安全协议
                    //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;

                    //证书问题
                    ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
                    var request = new HttpRequestMessage(HttpMethod.Post, WebConfig.Service_Aigc + METHOD);
                    this.SetLog(requestBody.MallID, requestJson, "", traceId);
                    request.Content = new StringContent(requestJson,Encoding.UTF8,"application/json");
                    httpClient.Timeout = TimeSpan.FromSeconds(WebConfig.Service_Aigc_Timeout);
                    try
                    {
                        StringBuilder stringBuilder = new StringBuilder();
                        var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
                        using (var s = await response.Content.ReadAsStreamAsync())
                        {
                            using (var reader = new StreamReader(s))
                            {
                                while (!reader.EndOfStream)
                                {
                                    var line = await reader.ReadLineAsync();
                                    stringBuilder.Append(line);
                                    writer.WriteLine(GetResponse(line, orderID));
                                    writer.Flush();
                                }
                                if (reader.EndOfStream)
                                {
                                    this.SetLog(requestBody.MallID, requestJson, stringBuilder.ToString(), traceId);
                                }

                            }

                        }

                    }

                    catch (Exception ex)

                    {
                        var m = new ChatModel();
                        m.Finish = true;
                        m.Msg = ex.Message;
                        m.OrderID = orderID;
                        this.SetLog(requestBody.MallID, requestJson, JsonConvert.SerializeObject(m), traceId, false);
                        writer.WriteLine(GetUrlEncode(ChatResponseUtil<ChatModel>.Error(-1, ex.Message, m)));
                        writer.Flush();
                    }



                }

            }

        }

        /// <summary>
        /// 获取成功响应内容
        /// </summary>
        /// <param name="jsonStr"></param>
        /// <returns></returns>
        public string GetResponse(string jsonStr, long orderID)
        {
            var m = GetObjByStr<JavaResponse<ChatModel>>(jsonStr);
            var model = new ChatModel();

            if (m.M != 1 || m.D.BizCode != 1)
            {
                model.Finish = true;
                var res = ChatResponseUtil<ChatModel>.Error(-1, m.D.Msg, model);
                return JsonConvert.SerializeObject(res);
            }
            else
            {
                model = m.D.Data;
                model.OrderID = orderID;
                var res = ChatResponseUtil<ChatModel>.Success(model);
                return JsonConvert.SerializeObject(res);
            }
        }


        /// <summary>
        /// 对象url编码
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public string GetUrlEncode(object obj)
        {
            return HttpUtility.UrlEncode(JsonConvert.SerializeObject(obj));
        }

        /// <summary>
        ///  json 反序列化
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public T GetObjByStr<T>(string jsonStr)
        {
            return JsonConvert.DeserializeObject<T>(jsonStr, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                MissingMemberHandling = MissingMemberHandling.Ignore
            });
        }


        /// <summary>
        /// 添加日志
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="req"></param>
        /// <param name="res"></param>
        public void SetLog(long mallId, string req, string res, string traceId, bool isOk = true)
        {
            //ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.AigcChat, "智能会话", AigcConfig.Base_Url + METHOD, traceId);
            //log.Request = req;
            //log.Response = res;
            //log.TraceID = traceId;
            //log.IsError = !isOk;

            //ThridApiLogService.GetInstance.AddLog(log);
        }
    }
}
