using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 加购立享福利 配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class JDCarCouponRightSet : IEntity<string>
    {
        /// <summary>
        /// 
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 是否智选
        /// </summary>
        public bool IsIntellegent { get; set; }

        /// <summary>
        /// 是否高亮展示
        /// </summary>
        public bool IsHighLight { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
        /// <summary>
        /// C端展示详情
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 售卖金额
        /// </summary>
        public int Price { get; set; }

        /// <summary>
        /// 限制类型：0（不限）、 1（每日）、2（有效期间）
        /// </summary>
        public int LimitType { get; set; }

        /// <summary>
        /// 每日限制次数
        /// </summary>
        public int DayLimitValue { get; set; }

        /// <summary>
        /// 有效期限制次数
        /// </summary>
        public int LimitValue { get; set; }

        /// <summary>
        /// 重置购买次数时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LimitBuyTime { get; set; }

        /// <summary>
        /// 重置修改人ID
        /// </summary>
        public long LimitBuyUpdatorID { get; set; }

        /// <summary>
        /// 重置修改人
        /// </summary>
        public string LimitBuyUpdator { get; set; }

        /// <summary>
        /// 配置目录
        /// </summary>
        public List<MutiVoucherCoupon> VoucherCoupons { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreatTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 可用库存
        /// </summary>
        public int StoreCount { get; set; }
    }

    public class MutiVoucherCoupon : VoucherCoupon
    {
        /// <summary>
        /// 卡券投放ID
        /// </summary>
        public string CardVoucherRealID { get; set; }

    }

    /// <summary>
    /// 投放券信息
    /// </summary>
    public class VoucherCoupon
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 券种类类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 券种类
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>                              
        public string Name { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public string StoreCount { get; set; }

        /// <summary>
        /// 可用库存
        /// </summary>
        public string StoreOverCount { get; set; }
        
       
        /// <summary>
        /// 券状态
        /// </summary>
        public string StatuName { get; set; }

    }
}
