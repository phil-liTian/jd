using System;
using Mallcoo.Extensions;
using Newtonsoft.Json;

namespace Mc.ClientUser.Util
{
    public class Loger
    {
        private readonly NLog.Logger _logger;

        public Loger()
        {
            _logger = NLogFactory.Instance;
        }

        private static Loger _instance = new Loger();
        /// <summary>
        /// 获取实例
        /// </summary>
        public static Loger GetInstance => _instance;

        public void LogInfo(string message, string fileName = null)
        {
            _logger.Info(message);
        }

        public void LogError(Exception ex, object dataObj)
        {
            _logger.Error(ex);
        }

        public void LogDebug(string message)
        {
            _logger.Debug(message);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <param name="bizName"></param>
        /// <param name="traceId"></param>
        public void LogBiz(long mallId, long uid,string bizName, string desc,
            string mobile = "", string traceId = "", object requestBody = null)
        {
            //traceId 可以通过两种方式获取
            //1、request.Header.TraceID
            //2、request.HttpContext.GetTraceID()
            // 业务日志调用
            var bizLogEntity = new BizLogEntity<SampleBizLogHeader, SampleBizLogBody>
            (
                header: new SampleBizLogHeader
                {
                    mallID = mallId,
                    uid = uid,
                    mobile = mobile,
                    bizName = bizName,
                    tracingId= traceId
                },
                body: new SampleBizLogBody()
                {
                    requestBody= requestBody!=null?JsonConvert.SerializeObject(requestBody):"",
                    desc = desc,
                    createTime = DateTime.Now
                }
            );

            _logger.LogBiz("crm", "", bizLogEntity);
        }
    }

    /// <summary>
    /// 业务日志消息头
    /// </summary>
    public class SampleBizLogHeader
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }

        /// <summary>
        /// UID, 登录用户ID  （用户中心UserID）
        /// </summary>
        public long uid { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 场景业务(各个业务系统传入较为准确的场景描述，如用户注册开卡、消费积分等)
        /// </summary>
        public string bizName { get; set; }

        /// <summary>
        /// 业务流程的Id
        /// </summary>
        public string tracingId { get; set; }
    }

    /// <summary>
    /// 业务日志消息实体
    /// </summary>
    public class SampleBizLogBody
    {
        /// <summary>        
        /// 描述（业务日志，各个业务节点写入，尽量详细具体）
        /// </summary>        
        public string desc { get; set; }

        /// <summary>
        /// 请求体
        /// </summary>
        public string requestBody { get; set; }

        /// <summary>        
        /// 创建时间 - 当前时间  
        /// </summary>        
        public DateTime createTime { get; set; }
    }
}
