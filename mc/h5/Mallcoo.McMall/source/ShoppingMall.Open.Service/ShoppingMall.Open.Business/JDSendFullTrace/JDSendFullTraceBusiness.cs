using ShoppingMall.OpenService.Repository;
using Newtonsoft.Json;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Entity;
using ShoppingMall.Open.Business.Model.JDSendFullTrace;
using System.Security.Cryptography;
using System.Configuration;
using ShoppingMall.Enum;
using MongoDB.Driver;

namespace ShoppingMall.Open.Business.JDSendFullTrace
{
    public class JDSendFullTraceBusiness
    {
        private EFContext context;

        #region GetInstance

        private static Lazy<JDSendFullTraceBusiness> _instance = new Lazy<JDSendFullTraceBusiness>(() => new JDSendFullTraceBusiness());
        public static JDSendFullTraceBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        private JDSendFullTraceBusiness()
        {
            this.context = new EFContext();
        }

        #region 仓储初始化
        /// <summary>
        /// 物流公司
        /// </summary>
        ExpressCompanyRepository expressCompanyRep
        {
            get { return RepositoryContainer.Resolve<ExpressCompanyRepository>(); }
        }

        /// <summary>
        /// 京东速配自动下单任务
        /// </summary>
        private static JDSendCreateTaskRepository JDSendCreateTaskRepo
        {
            get { return RepositoryContainer.Resolve<JDSendCreateTaskRepository>(); }
        }
        #endregion

        #region 状态值
        /// <summary>
        /// 发货方式
        /// </summary>
        public readonly static Dictionary<string, JDSendStatus> JDSendStatusDic = new Dictionary<string, JDSendStatus>()
        {
            {"已创建",JDSendStatus.Created},
            {"抢单成功",JDSendStatus.Graped},
            {"取货失败",JDSendStatus.PickUpFailed},
            {"超时未抢单",JDSendStatus.TimeOut},
            {"配送员收货",JDSendStatus.PickUped},
            {"骑士到店",JDSendStatus.OnShop},
            {"拒收",JDSendStatus.Refused},
            {"妥投",JDSendStatus.Completed},
        };
        #endregion

        /// <summary>
        /// 全程跟踪
        /// </summary>
        /// <param name="requestContent"></param>
        /// <returns></returns>
        public JDSendFullTraceResponse FullTrace(JDSendFullTraceRequest request)
        {
            JDSendFullTraceResponse response = new JDSendFullTraceResponse();

            //1.验签
            VerifySign(request, response);
            if (response.statusCode != 0)
            {
                return response;
            }
            using (EFContext efContext = new EFContext())
            {
                Request_Body request_Body=JsonConvert.DeserializeObject<Request_Body>(request.request_body);

                //2.对requstBody数据验证
                Order order = CheckRequestBody(request_Body, response, efContext);
                if (response.statusCode != 0)
                {
                    return response;
                }

                //3.加入ExpressFollow中
                var jdExpressCompany = expressCompanyRep.GetList(x => x.CompanyName.Contains("京东")).FirstOrDefault();
                var follow = request_Body.ToExpressFollow(jdExpressCompany.CompanyCode);
                var status = request_Body.ToCurrentStatus(JDSendStatusDic);
                new ExpressUnitOfWork().Update(order.ID, new List<ExpressFollow>() { follow}, status, "");

                //4.更新订单表 京东速配状态
                order.JDSendStatus = JDSendStatusDic[request_Body.traceNode];
                order.JDSendMark = request_Body.traceMark;

                efContext.Update<Order>(order);
                efContext.SaveChanges();

                //5. 更新京东速配自主下单任务表
                var jdSCT = JDSendCreateTaskRepo.Get(x => x.OrderID == order.ID, sortExp: x => x.CreateTime, sortType: MongoDB.Repository.SortType.Descending);
                if (jdSCT != null)
                {
                    JDSendCreateTaskRepo.UpdateOne(x => x.ID == jdSCT.ID, u => u
                                  .Set(r => r.JDSendStatus, JDSendStatusDic[request_Body.traceNode])
                                  .Set(r => r.JDSendMark, request_Body.traceMark));
                }
            }

            return response;
        }

        /// <summary>
        /// 检查RequestBody数据
        /// </summary>
        /// <param name="requestBody"></param>
        /// <returns></returns>
        public Order CheckRequestBody(Request_Body requestBody, JDSendFullTraceResponse response,EFContext efContext)
        {
            Order order = null;

            var VendorCode= ConfigurationManager.AppSettings["VendorCode"].ToString();
            var VendorName= ConfigurationManager.AppSettings["VendorName"].ToString();

            if (requestBody == null)
            {
                response.statusCode = 1;
                response.statusMessage = "requestBody为空或格式异常";
                return order;
            }

            if (requestBody.vendorCode != VendorCode || requestBody.vendorName != VendorName)
            {
                response.statusCode = 1;
                response.statusMessage = "青龙业主号或名称不匹配";
                return order;
            }

            if (JDSendStatusDic.ContainsKey(requestBody.traceNode) == false)
            {
                response.statusCode = 1;
                response.statusMessage = "物流配送操作节点:" + requestBody.traceNode+"异常";
                return order;
            }
            long orderID = Convert.ToInt64(requestBody.orderId.Substring(0, requestBody.orderId.Length - 1));

            order = efContext.Orders.Where(x => x.ID == orderID && x.ExpressNumber == requestBody.waybillCode).FirstOrDefault();

            if (order == null)
            {
                response.statusCode = -1;
                response.statusMessage = "查询订单数据失败，订单ID：" + requestBody.orderId + "，物流ID：" + requestBody.waybillCode;
                return order;
            }

            return order;
        }

        #region Private Method

        /// <summary>
        /// 获取加签后的回调请求对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="requestContent"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        protected void VerifySign(JDSendFullTraceRequest requestContent, JDSendFullTraceResponse response)
        {
            SortedDictionary<string, string> param = new SortedDictionary<string, string>();

            //验签参数
            param.Add("request_body", requestContent.request_body);
            param.Add("timestamp", requestContent.timestamp);

            var encryptKey = ConfigurationManager.AppSettings["EncryptKey"].ToString();

            //1.对request_body +timestamp+encryptKey 加签
            var sign = GetSignJDSendFullTrace(param, encryptKey);

            //2. 对request进行验签
            if (sign != requestContent.token)
            {
                //验签失败
                response.statusCode = 1;
                response.statusMessage = "对回调请求request验签失败！";
            }

        }

        /// <summary>
        /// 获取签名,京东速配的签名方式
        /// </summary>
        /// <param name="parameters">组成签名的参数</param>
        /// <param name="encryptKey">secret</param>
        /// <returns></returns>
        private string GetSignJDSendFullTrace(SortedDictionary<string, string> parameters, string encryptKey)
        {
            //参数排序
            var str = new StringBuilder();
            foreach (var kv in parameters)
            {
                if (!string.IsNullOrWhiteSpace(kv.Key) && !string.IsNullOrWhiteSpace(kv.Value))
                {
                    str.Append(kv.Value);
                }
            }
            // 使用MD5加密转大写
            var result = EncryptMD5(str + encryptKey).ToLower();
            return result;
        }

        //<summary>
        /// 给一个字符串进行MD5加密
        ///</summary>
        ///<param name="strText">待加密字符串</param>
        ///<returns>加密后的字符串</returns>
        private string EncryptMD5(string strText)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] hashBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(strText));

            return string.Join("", hashBytes.Select(i => i.ToString("x2")));
        }

        /// <summary>
        /// Object To Json
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private string ToJson(object request)
        {
            JsonSerializerSettings settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            };

            return JsonConvert.SerializeObject(request, settings);
        }
        
        #endregion
    }

}
