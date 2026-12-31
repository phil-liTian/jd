using Mc.PayCenter.Enum.OffLine;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 商圈边界出入记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OffLineBusinessBoundaryRecord : IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 用户OpenId
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// AppId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNumber { get; set; }

        /// <summary>
        /// 边界跨域方式：目前仅支持车场的出入场，
        /// 目前从微信那边得到的结果是有以下四种情况
        /// 1、支付前5小时内定位命中商圈边界
        /// 2、门店下单有回传在所属商圈门店编号
        /// 3、停车到场
        /// 4、无圈外交易的单店
        /// </summary>
        public BoundaryCrossMethod BoundaryCrossMethod { get; set; }

        /// <summary>
        /// 边界跨入还是跨出
        /// </summary>
        public BoundayCrossType BoundayCrossType { get; set; }

        /// <summary>
        /// 插入时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 事件发生事件
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CrossTime { get; set; }

        /// <summary>
        /// 跨越结果
        /// </summary>
        public string CrossResult { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailReason { get; set; }

        /// <summary>
        /// 品牌Id
        /// </summary>
        public string BrandId { get; set; }
    }
}
