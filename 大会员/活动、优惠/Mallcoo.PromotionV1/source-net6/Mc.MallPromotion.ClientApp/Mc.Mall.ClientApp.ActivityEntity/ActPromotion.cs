using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.ActivityEntity
{
    /// <summary>
    /// 活动实体
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class Promotion : Mc.Mall.Entity.Promotion
    {
        /// <summary>
        /// 有序活动头图，首张同步为 Photo
        /// </summary>
        public List<string> Photos { get; set; }

        /// <summary>
        /// 是否自动轮播活动头图
        /// </summary>
        public bool IsSupportCarousel { get; set; } = false;

        /// <summary>
        /// 自动轮播间隔（秒）：1、3、5、10
        /// </summary>
        public int CarouselFrequency { get; set; } = 3;

        /* /// <summary>
         /// 是否开启
         /// </summary>
         public bool IsUseSeesionLimit { get; set; } = false;
         /// <summary>
         /// 同一个日期下最多可报名场次
         /// </summary>
         public int DateSessionCount { get;set; }
         /// <summary>
         /// 同一个日期下最多可报名人次
         /// </summary>
         public int DatePersionCount { get; set; }*/

        /// <summary>
        /// 单日场次限制
        /// </summary>
        public int? DayCycleSessionLimit { get; set; }
        /// <summary>
        /// 单日人次限制
        /// </summary>
        public int? DayCyclePersionLimit { get; set; }
        
        /// <summary>
        /// 是否开启会员优惠价
        /// </summary>
        public bool IsOpenMemberPrice { get; set; }
        
        /// <summary>
        /// 会员优惠价列表
        /// </summary>
        public List<MemberPriceItem> MemberPriceList { get; set; }

        /// <summary>
        /// 活动地址
        /// </summary>
        public string ActAddress { get; set; }

        /// <summary>
        /// 特殊标签列表
        /// </summary>
        public List<SpecialTagItem> SpecialTagList { get; set; }

        /// <summary>
        /// 活动筛选项列表
        /// </summary>
        public List<ActFilterItem> ActFilterList { get; set; }

        /// <summary>
        /// 用户身份列表，取值见 UserIdentity，与后台活动实体的同名字段一致；未配置表示所有用户可见
        /// </summary>
        public List<string> UserIdentityList { get; set; }

    }

    

    [Serializable]
    [BsonIgnoreExtraElements]
    public class MemberPriceItem
    {
        /// <summary>
        /// 会员ID
        /// </summary>
        public string MemberID { get; set; }
        /// <summary>
        /// 会员类型
        /// </summary>
        public string MemberType { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public int PayType { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        public decimal TotalAmount { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal PayAmount { get; set; }
        /// <summary>
        /// 支付积分
        /// </summary>
        public int DeductionBonus { get; set; }
        /// <summary>
        /// 会员名称
        /// </summary>
        public string MemberName { get; set; }
    }

    /// <summary>
    /// 特殊标签项
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SpecialTagItem
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }

    /// <summary>
    /// 活动筛选项
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ActFilterItem
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }
}
