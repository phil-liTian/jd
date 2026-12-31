using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Entity
{
    /// <summary>
    /// 商户信息
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class JoinShop
    {
        /// <summary>
        ///商家ID
        /// </summary>
        public long ID;

        /// <summary>
        ///商家名称
        /// </summary>
        public string Name;

        /// <summary>
        ///商家Logo
        /// </summary>
        public string Logo;

        /// <summary>
        /// 猫酷业态ID
        /// </summary>
        public int CommercialTypeID;

        /// <summary>
        /// 猫酷业态名称
        /// </summary>
        public string CommercialTypeName;
    }

    /// <summary>
    /// 会员卡级
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MallCardType
    {
        /// <summary>
        ///卡样类别
        /// </summary>
        public long ID;

        /// <summary>
        ///卡样类别
        /// </summary>
        public string Name;

        /// <summary>
        /// 是否付费会员
        /// </summary>
        public bool IsVipCard { get; set; } = false;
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
        /// 单次兑换发放数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public string  StoreCount { get; set; }

        /// <summary>
        /// 可用库存
        /// </summary>
        public string StoreOverCount { get; set; }
        /// <summary>
        /// 核销方
        /// </summary>
        public string  Verification { get; set; }
        /// <summary>
        /// 核销商户
        /// </summary>
        public string JoinShopStr { get; set; }
        /// <summary>
        /// 核销商户
        /// </summary>
        [BsonIgnore]
        public List<long> ShopIDList { get; set; }
        /// <summary>
        /// 是否支持口令验证
        /// </summary>
        public string IsPwdForVerify { get; set; }
        /// <summary>
        /// 券状态
        /// </summary>
        public string StatuName { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string YXQ { get; set; }

        /// <summary>
        /// 开始时间  
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 结束时间  
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
    }
}
