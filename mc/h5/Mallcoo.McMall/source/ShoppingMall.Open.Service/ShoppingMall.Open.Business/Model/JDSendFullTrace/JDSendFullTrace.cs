using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Open.Business.Model.JDSendFullTrace
{
    public class JDSendFullTraceRequest
    {
        public string message_id { get; set; }

        public string token { get; set; }

        public string format { get; set; }

        public string request_body { get; set; }

        public string timestamp { get; set; }

    }

    public class Request_Body
    {
        public string vendorCode { get; set; }

        public string vendorName { get; set; }

        /// <summary>
        /// 运单号
        /// </summary>
        public string waybillCode { get; set; }

        public string traceNode { get; set; }

        public string traceMark { get; set; }

        /// <summary>
        /// 商家自有订单号
        /// </summary>
        public string orderId { get; set; }

        /// <summary>
        /// 操作员姓名
        /// </summary>
        public string @operator { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public string operateTime { get; set; }

        /// <summary>
        /// 配送员电话
        /// </summary>
        public string courierTel { get; set; }

        /// <summary>
        /// 配送员ID
        /// </summary>
        public string operatorId { get; set; }

        public ExpressCurrentStatus ToCurrentStatus(Dictionary<string, JDSendStatus> jdSendStatusDic)
        {
            if (jdSendStatusDic[this.traceNode]==JDSendStatus.Graped)
            {
                return ExpressCurrentStatus.SendPieces;
            }
            if (jdSendStatusDic[this.traceNode] == JDSendStatus.PickUpFailed)
            {
                return ExpressCurrentStatus.Difficult;
            }
            if (jdSendStatusDic[this.traceNode] == JDSendStatus.TimeOut)
            {
                return ExpressCurrentStatus.Difficult;
            }
            if (jdSendStatusDic[this.traceNode] == JDSendStatus.PickUped)
            {
                return ExpressCurrentStatus.SendPieces;
            }
            if (jdSendStatusDic[this.traceNode] == JDSendStatus.OnShop)
            {
                return ExpressCurrentStatus.SendPieces;
            }
            if (jdSendStatusDic[this.traceNode] == JDSendStatus.Refused)
            {
                return ExpressCurrentStatus.CustomerRefusal;
            }
            if (jdSendStatusDic[this.traceNode] == JDSendStatus.Completed)
            {
                return ExpressCurrentStatus.CustomerSign;
            }

            return ExpressCurrentStatus.Difficult;
        }

        public ExpressFollow ToExpressFollow(string jdCompanyCode)
        {
            var ret = new ExpressFollow()
            {
                ExpressNumber = this.waybillCode,
                CompanyCode = jdCompanyCode,
                ExpressContext = this.traceMark,
                CreateTime = DateTime.Now,
                FollowTime = Convert.ToDateTime(this.operateTime),
                Status = Mallcoo.Lib.Enum.Status.Normal
            };
            return ret;
        }
    }

    public class JDSendFullTraceResponse
    {
        /// <summary>
        /// 0： 成功， 1：参数异常， -1：系统异常
        /// </summary>
        public int statusCode { get; set; }

        public string statusMessage { get; set; }

    }
}