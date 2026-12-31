using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 投放点
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DeliveryPoint : IAutoIncr<long>
    {
        #region 常量

        /// <summary>
        /// 投放点ID
        /// </summary>
        public const string DPID = "DPID";

        #endregion

        /// <summary>
        /// 投放点ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID(仅为查询无实际意义)
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 投放点类型(仅为查询无实际意义)
        /// </summary>
        public PQRTPutInType DPType { get; set; }

        /// <summary>
        /// 小票二维码ID
        /// </summary>
        [BsonElement(SmallTicketQrCode.STQCID)]
        public long SmallTicketQrCodeID { get; set; }

        /// <summary>
        /// 第三方ID(商户ID、商场ID、其他ID)
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 第三方名称(商户名称、商场名称、其他名称)
        /// </summary>
        public string ThirdPartyName { get; set; }

        /// <summary>
        /// 投放库存总数
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 已下载数量
        /// </summary>
        public int DownloadCount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public DeliveryPoint()
        {
            State = State.Normal;
        }
    }
}
