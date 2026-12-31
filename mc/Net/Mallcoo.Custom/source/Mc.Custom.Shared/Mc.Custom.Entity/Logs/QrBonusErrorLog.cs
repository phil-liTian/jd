using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Logs
{
    /// <summary>
    /// 扫码积分错误日志
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class QRBonusErrorLog : LBaseMPEntity
    {
        public long UID { get; set; }
        /// <summary>
        /// 接口返回Code
        /// </summary>
        public int Code { get; set; }
        /// <summary>
        /// 接口返回信息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public string Money { get; set; }
        /// <summary>
        /// 商户ID/商户Code/商户外部ID
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ConsumeTime { get; set; }
        /// <summary>
        /// 二维码内容
        /// </summary>
        public string QRContent { get; set; }
        ///// <summary>
        ///// 错误类型
        ///// </summary>
        //public int ErrorType { get; set; }
    }
}
