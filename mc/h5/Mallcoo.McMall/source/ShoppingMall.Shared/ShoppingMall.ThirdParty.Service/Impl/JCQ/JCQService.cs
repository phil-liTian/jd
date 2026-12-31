using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Open.Repository.Mongo;
using ShoppingMall.OpenEntity;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JCQ;
using ShoppingMall.ThirdParty.Service.Model.JCQ.Request;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT;
using ShoppingMall.ThirdParty.Service.Model.JD.JDSendCheck;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;

namespace ShoppingMall.ThirdParty.Service.Impl.JD
{
    /// <summary>
    /// 京东开普勒MQ服务
    /// </summary>
    public class JCQService : BaseService
    {
        #region GetInstance

        private static Lazy<JCQService> _instance = new Lazy<JCQService>(() => new JCQService());
        public static JCQService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        
        public JCQService()
        {
        }
        #endregion

        #region init
        /// <summary>
        /// 京东开普勒商品AccessToken获取
        /// </summary>
        public JDCPTAccessTokenRepository JDCPTAccessTokenRepository
        {
            get { return RepositoryContainer.Resolve<JDCPTAccessTokenRepository>(); }
        }

        /// <summary>
        /// JCQ消息本地记录 仓储
        /// </summary>
        public class JCQMessageRecordRepository : ShoppingMallBaseRepository_Mongo<JCQMessageRecord, string> { }
        JCQMessageRecordRepository JCQMessageRecordRep
        {
            get { return RepositoryContainer.Resolve<JCQMessageRecordRepository>(); }
        }
        #endregion
        /// <summary>
        ///  获取消息
        /// </summary>
        /// <param name="topic"></param>
        /// <param name="ack">是否自动确认消息</param>
        /// <param name="size">每次获取消息数量</param>
        /// <returns></returns>
        public HttpProxyResultResponse<MessageResult<T>> GetMessages<T>(string topic,string ack,int size=1) where T : class, new()
        {
            HttpProxyResultResponse<MessageResult<T>> response = new HttpProxyResultResponse<MessageResult<T>>();
            try
            {
                #region 请求初始化

                //公共请求参数
                GetMessageParameters getMsgParas = new GetMessageParameters()
                {
                    topic = topic,
                    consumerGroupId = "open_message_304135701272",//https://open-console.jd.com/#/app/index中查看订阅消费组信息
                    size = size,//考虑线上、测试环境都同时消费JCQ消息的问题，每次仅获取一条，方便后续的ack或者重新推送，测试环境暂不考虑
                    ack = ack,
                };
                var getMsgParasJson = CommonUtil.ToJson(getMsgParas);
                var getMsgParasDic = CommonUtil.JsonToDictionary(getMsgParasJson);

                //公共请求头
                Dictionary<string, string> headerDic = JCQ_GetReqHeaders();

                //获取加密源串
                SortedDictionary<string, string> signSource = JCQ_GetSignResouce(headerDic, getMsgParasDic);

                //进行hmac-sha1加密得到的字符串,再用Base64编码
                string signStr = JCQ_GetSign(signSource);

                //sign串加入header中
                headerDic.Add("signature", signStr);

                //Get请求 
                var client = HttpClientFactory.GetHttpClient();

                #endregion

                string url = System.Configuration.ConfigurationManager.AppSettings["JCQ_EndPoint"]+"messages";
                string requestUrl = BuildGetUrlObject(url, getMsgParasDic);
                
                response = client.HttpGetAsync<HttpProxyResultResponse<MessageResult<T>>>(requestUrl,headerDic).Result;
                List<JCQMessageRecord> recordList = new List<JCQMessageRecord>();
                if (response.result != null && response.result.messages != null)
                {
                    #region 插入记录

                    foreach (var message in response.result.messages)
                    {
                        message.MessageBody = JsonConvert.DeserializeObject<T>(message.messageBody);

                        recordList.Add(new JCQMessageRecord()
                        {
                            TopicName = topic,
                            MessageId = message.messageId,
                            MessageBody = message.messageBody,
                            UpdateTime = DateTime.Now
                        });
                    }
                    if (recordList.Count > 0)
                    {
                        JCQMessageRecordRep.InsertBatch(recordList);
                    }

                    #endregion
                }

                return response;

            }
            catch (Exception ex)
            {
                response.error = new ErrorResponse()
                {
                    code = -1,
                    message = ex.ToString(),
                    status = "INTERNAL"
                };
                return response;
            }
        }

        /// <summary>
        /// 手动ack
        /// </summary>
        /// <param name="topic"></param>
        /// <param name="ackAction"></param>
        /// <param name="ackIndex"></param>
        /// <returns></returns>
        public HttpProxyACKResultResponse AckMessage(string topic,string ackAction, string ackIndex)
        {
            HttpProxyACKResultResponse response = new HttpProxyACKResultResponse();

            HttpProxyACKRequest ackRequest = new HttpProxyACKRequest()
            {
                topic=topic,
                consumerGroupId= "open_message_304135701272",//https://open-console.jd.com/#/app/index中查看订阅消费组信息
                ackAction = ackAction,
                ackIndex=ackIndex,
            };

            string result = string.Empty;

            try
            {

                var getMsgParasJson = CommonUtil.ToJson(ackRequest);
                var getMsgParasDic = CommonUtil.JsonToDictionary(getMsgParasJson);

                //公共请求头
                Dictionary<string, string> headerDic = JCQ_GetReqHeaders();

                //获取加密源串
                SortedDictionary<string, string> signSource = JCQ_GetSignResouce(headerDic, getMsgParasDic);

                //进行hmac-sha1加密得到的字符串,再用Base64编码
                string signStr = JCQ_GetSign(signSource);

                //sign串加入header中
                headerDic.Add("signature", signStr);

                string url = System.Configuration.ConfigurationManager.AppSettings["JCQ_EndPoint"] + "ack";
                response = Common.CommonUtil.PostRequestWithHeader<HttpProxyACKResultResponse>(url, headerDic, getMsgParasJson, out result);

                return response;
            }
            catch (Exception ex)
            {
                response.error = new ErrorResponse()
                {
                    code = -1,
                    message = ex.ToString(),
                    status = "INTERNAL"
                };
                return response;
            }
        }

    }
}
