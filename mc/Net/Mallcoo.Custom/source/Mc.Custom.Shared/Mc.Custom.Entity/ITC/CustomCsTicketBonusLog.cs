using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ITC
{
    /// <summary>
    /// 
    /// </summary>

    [BsonIgnoreExtraElements]
    public class CustomCsTicketBonusLog : LBaseMPEntity
    {
        /// <summary>
        /// 有参构造函数
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="refId"></param>
        /// <param name="operatorId"></param>
        /// <param name="_operator"></param>
        /// <param name="operationDesc"></param>
        /// <param name="thirdLog"></param>
        public CustomCsTicketBonusLog(long mallId,long refId,long operatorId,string _operator,string operationDesc,string thirdLog) 
        {
            this.MallID = mallId;
            this.RefID = refId;
            this.OperatorId = operatorId;
            this.Operator = _operator;
            this.OperationDesc = operationDesc;
            this.ThirdLog = thirdLog;
            this.CreateTime = DateTime.Now;
        }
        /// <summary>
        /// 无参构造函数
        /// </summary>
        public CustomCsTicketBonusLog() { 

        }
        /// <summary>
        /// CustomCsTicketBonus表ID
        /// </summary>
        public long RefID { get; set; }
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorId { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
        /// <summary>
        /// 说明
        /// </summary>
        public string OperationDesc { get; set; }

        /// <summary>
        /// 第三方接口操作日志
        /// </summary>
        public string ThirdLog { get; set; }
    }
}
