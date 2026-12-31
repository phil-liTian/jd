using Mallcoo.Extensions;
using NLog;
using System;

namespace Mc.PayCenter.Util
{
    public class Log
    {
        string _name;
        private readonly ILogger _logger = NLogFactory.Instance;
        public Log(string name)
        {
            _name = name;
        }

        public void Info(string messageFormat, params object[] pars)
        {
            if (pars != null && pars.Length > 0)
            {
                _logger.Info(messageFormat, pars);
            }
            else
            {
                _logger.Info(messageFormat);
            }
        }

        public void Error(Exception ex)
        {
            _logger.Error(ex);
        }

        public void Error(Exception ex, string message)
        {
            _logger.Error(ex, message);
        }

        public void Error(string messageFormat, params object[] pars)
        {
            if (pars != null && pars.Length > 0)
            {
                _logger.Error(messageFormat, pars);
            }
            else
            {
                _logger.Error(messageFormat);
            }

        }

        public void Debug(string messageFormat, params object[] pars)
        {
            if (pars != null && pars.Length > 0)
            {
                _logger.Debug(messageFormat, pars);
            }
            else
            {
                _logger.Debug(messageFormat);
            }
        }

        public void BizInfo(long mallId, string tracingId, string orderId, string orderNo, decimal amount, int channel)
        {
            // 业务日志调用
            var bizLogEntity = new BizLogEntity<BizLogHeaderModel, BizLogBodyModel>
            (
                header: new BizLogHeaderModel
                {
                    mallID = mallId,
                    bizName = "paycenter",
                    tracingId = tracingId,
                    payOrderId = orderId,
                    payOrderNo = orderNo,
                },
                body: new BizLogBodyModel()
                {
                    desc = $"支付业务操作已完成 支付单号：{orderId}, 支付业务单号：{orderNo}, 支付金额：{amount}元，支付渠道：{channel}",
                    createTime = DateTime.Now
                }
            );

            // 记录业务日志实体的同时，携带业务日志消息
            _logger.LogBiz("paycenter", "支付业务操作已完成", bizLogEntity);
        }

        public void BizError(long mallId, string tracingId, string message, string orderId, string orderNo)
        {
            var bizLogEntity = new BizLogEntity<BizLogHeaderModel, BizLogBodyModel>
            (
                header: new BizLogHeaderModel
                {
                    mallID = mallId,
                    bizName = "paycenter",
                    tracingId = tracingId,
                    payOrderId = orderId,
                    payOrderNo = orderNo,
                },
                body: new BizLogBodyModel()
                {
                    desc = $"支付业务操作失败 支付单号：{orderId}, 支付业务单号：{orderNo}, 失败原因：{message}",
                    createTime = DateTime.Now
                }
            );

            // 记录业务日志实体的同时，携带业务日志消息
            _logger.LogBiz("paycenter", "支付业务操作失败", bizLogEntity);
        }
    }

    /// <summary>
    /// 业务日志消息头
    /// </summary>
    public class BizLogHeaderModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }

        /// <summary>
        /// UID,登录用户ID
        /// </summary>
        public long uid { get; set; }

        /// <summary>
        /// 场景业务
        /// </summary>
        public string bizName { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string payOrderId { get; set; }
        /// <summary>
        /// 支付业务单号
        /// </summary>
        public string payOrderNo { get; set; }

        /// <summary>
        /// 业务流程的Id
        /// </summary>
        public string tracingId { get; set; }
    }

    /// <summary>
    /// 业务日志消息实体
    /// </summary>
    public class BizLogBodyModel
    {
        /// <summary>        
        /// 描述        
        /// </summary>        
        public string desc { get; set; }

        /// <summary>        
        /// 创建时间        
        /// </summary>        
        public DateTime createTime { get; set; }
    }
}
