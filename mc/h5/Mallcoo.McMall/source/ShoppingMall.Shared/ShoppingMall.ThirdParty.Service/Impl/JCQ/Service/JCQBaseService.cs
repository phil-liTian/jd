using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JCQ;
using ShoppingMall.ThirdParty.Service.Model.JCQ.Request;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JCQ.Service
{
    /// <summary>
    /// JCQ消息 请求基础service
    /// </summary>
    public abstract class JCQBaseService<TEntity> : BaseService
    {

        /// <summary>
        /// 接口地址
        /// </summary>
        public string ActionUrl = System.Configuration.ConfigurationManager.AppSettings["JCQ_EndPoint"] + "messages";

        /// <summary>
        /// 订阅消费组
        /// https://open-console.jd.com/#/app/index中查看订阅消费组信息
        /// </summary>
        private string consumerGroupId = "open_message_304135701272";

        /// <summary>
        /// 接口名称
        /// </summary>
        public abstract string ApiName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public abstract string Topic { get; set; }

        /// <summary>
        /// 是否自动确认消息
        /// </summary>
        public abstract string Ack { get; set; }

        /// <summary>
        /// 每次获取消息数量
        /// </summary>
        public abstract int Size { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="topic"></param>
        /// <param name="ack"></param>
        /// <param name="size"></param>
        /// <param name="timeOut">默认150s (nginx 总体超时时间为3min)</param>
        /// <returns></returns>
        public async Task<HttpProxyResultResponse<MessageResult<TEntity>>> GetMessages(string searchId = "", int timeOut = 150)
        {
            HttpProxyResultResponse<MessageResult<TEntity>> response = new HttpProxyResultResponse<MessageResult<TEntity>>();
            //公共请求参数
            GetMessageParameters getMsgParas = new GetMessageParameters()
            {
                topic = Topic,
                consumerGroupId = consumerGroupId,
                size = Size,//考虑线上、测试环境都同时消费JCQ消息的问题，每次仅获取一条，方便后续的ack或者重新推送，测试环境暂不考虑
                ack = Ack,
            };
            if (string.IsNullOrWhiteSpace(searchId)) { searchId = Topic; }
            string resStr = string.Empty;
            ThirdApiLog log = new ThirdApiLog();
            Stopwatch sw = new Stopwatch();
            try
            {
                //请求参数 处理
                var getMsgParasDic = CommonUtil.JsonToDictionary(CommonUtil.ToJson(getMsgParas));

                //公共请求头
                Dictionary<string, string> headerDic = GetHeader(getMsgParasDic);

                //请求链接
                string requestUrl = BuildGetUrlObject(ActionUrl, getMsgParasDic);
                log = ThridApiLogService.GetInstance.GetLog(0, ThirdApiType.JCQ, ApiName, requestUrl, searchId);
                sw.Start();
                //Get请求 
                resStr = await HttpHelper.GetAsync(requestUrl, headerDic, timeOut);
                response = JsonConvert.DeserializeObject<HttpProxyResultResponse<MessageResult<TEntity>>>(resStr);
                if (response.result != null && response.result.messages != null)
                {
                    //messageBody 需要再次序列化
                    foreach (var message in response.result.messages)
                    {
                        message.MessageBody = JsonConvert.DeserializeObject<TEntity>(message.messageBody);
                    }
                }
                log.Response = resStr;
                log.Code = response?.error?.code + "" ?? "1";
                log.Desc = response?.error?.message ?? response?.requestId??"";
                return response;

            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                response.error = new ErrorResponse()
                {
                    code = -1,
                    message = ex.ToString(),
                    status = "INTERNAL"
                };
                return response;
            }
            finally
            {
                sw.Stop();
                log.Request = JsonConvert.SerializeObject(getMsgParas);
                log.Time = sw.ElapsedMilliseconds;
                ThridApiLogService.GetInstance.AddLog(log);
            }
        }

        /// <summary>
        /// 获取公共请求头
        /// </summary>
        /// <param name="getMsgParasDic"></param>
        /// <returns></returns>
        private Dictionary<string, string> GetHeader(Dictionary<string, object> getMsgParasDic)
        {

            //公共请求头
            Dictionary<string, string> headerDic = JCQ_GetReqHeaders();

            //获取加密源串
            SortedDictionary<string, string> signSource = JCQ_GetSignResouce(headerDic, getMsgParasDic);

            //进行hmac-sha1加密得到的字符串,再用Base64编码
            string signStr = JCQ_GetSign(signSource);

            //sign串加入header中
            headerDic.Add("signature", signStr);
            return headerDic;
        }


        /// <summary>
        /// JCQ消息手动ack
        /// </summary>
        /// <returns></returns>
        public async Task<HttpProxyACKResultResponse> AckMessage(string ackIndex,string ackAction= "SUCCESS",string searchId="") {

            HttpProxyACKResultResponse response = new HttpProxyACKResultResponse();

            HttpProxyACKRequest ackRequest = new HttpProxyACKRequest()
            {
                topic = Topic,
                consumerGroupId = consumerGroupId,
                ackAction = ackAction,
                ackIndex = ackIndex,
            };
            if (string.IsNullOrWhiteSpace(searchId)) { searchId = Topic+"_ACK"; }
            string resStr = string.Empty;
            ThirdApiLog log = new ThirdApiLog();
            Stopwatch sw = new Stopwatch();
            try
            {

                var getMsgParasJson = CommonUtil.ToJson(ackRequest);
                var getMsgParasDic = CommonUtil.JsonToDictionary(getMsgParasJson);

                //公共请求头
                Dictionary<string, string> headerDic = GetHeader(getMsgParasDic);

                string url = System.Configuration.ConfigurationManager.AppSettings["JCQ_EndPoint"] + "ack";
                log = ThridApiLogService.GetInstance.GetLog(0, ThirdApiType.JCQ, ApiName, url, searchId);
                sw.Start();
                resStr = await HttpHelper.PostAsync(url, getMsgParasJson, headerDic);
                response = JsonConvert.DeserializeObject<HttpProxyACKResultResponse>(resStr, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                });
                log.Response = resStr;
                log.Code = response?.error?.code + "" ?? "1";
                log.Desc = response?.error?.message ?? response?.requestId ?? "";
                return response;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                response.error = new ErrorResponse()
                {
                    code = -1,
                    message = ex.ToString(),
                    status = "INTERNAL"
                };
                return response;
            }
            finally
            {
                sw.Stop();
                log.Request = JsonConvert.SerializeObject(ackRequest);
                log.Time = sw.ElapsedMilliseconds;
                ThridApiLogService.GetInstance.AddLog(log);
            }
        }
    }
}
