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
    [BsonIgnoreExtraElements]
    public class ShopCateringConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>

        public string ShopName { get; set; }

        /// <summary>
        /// 第三方商户ID
        /// </summary>
        public string ThirdPartyShopID { get; set; }

        /// <summary>
        /// 营业时间段1
        /// </summary>
        public string OperationTime1 { get; set; }

        /// <summary>
        /// 营业时间段2
        /// </summary>
        public string OperationTime2 { get; set; }

        /// <summary>
        /// 营业时间类型
        /// </summary>
        public OperatingType OperatingType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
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
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime QueueUpUpdateTime { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long QueueUpUpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string QueueUpUpdator { get; set; }
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BookUpdateTime { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long BookUpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string BookUpdator { get; set; }
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrderDishesUpdateTime { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long OrderDishesUpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string OrderDishesUpdator { get; set; }
        /// <summary>
        /// 业态
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 业态ID
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// <summary>
        /// 第三方名称
        /// </summary>
        public string ThirdPartyName { get; set; }
        /// <summary>
        /// 是否开启排号
        /// </summary>
        public bool IsQueueUp { get; set; }
        /// <summary>
        /// 普通排号限制
        /// </summary>
        public Qualification QueueUpQualification { get; set; }
        /// <summary>
        /// 普通排号积分设置
        /// </summary>
        public BonusQualification QueueUpBonusSetting { get; set; }
        /// <summary>
        /// 排号须知
        /// </summary>
        public string QueueUpNotice { get; set; }
        /// <summary>
        /// 排号引导话术
        /// </summary>
        public string QueueUpGuide { get; set; }
        /// <summary>
        /// 队列单位
        /// </summary>
        public string QueueUnit { get; set; }

        /// <summary>
        /// VIP队列单位
        /// </summary>
        public string VIPQueueUnit { get; set; }
        /// <summary>
        /// 是否开启VIP排号
        /// </summary>
        public bool IsVIPQueueUp { get; set; }
        /// <summary>
        /// VIP排号限制
        /// </summary>
        public Qualification VIPQueueUpQualification { get; set; }
        /// <summary>
        /// VIP排号积分设置
        /// </summary>
        public BonusQualification VIPQueueUpBonusSetting { get; set; }
        /// <summary>
        /// VIP排号须知
        /// </summary>
        public string VIPQueueUpNotice { get; set; }
        /// <summary>
        /// VIP排号引导话术
        /// </summary>
        public string VIPQueueUpGuide { get; set; }
        /// <summary>
        /// 是否开启订座
        /// </summary>
        public bool IsBook { get; set; }
        /// <summary>
        /// 订座限制
        /// </summary>
        public Qualification BookQualification { get; set; }
        /// <summary>
        /// 订座积分设置
        /// </summary>
        public BonusQualification BookBonusSetting { get; set; }
        /// <summary>
        /// 订座须知
        /// </summary>
        public string BookNotice { get; set; }
        /// <summary>
        /// 订座引导话术
        /// </summary>
        public string BookGuide { get; set; }
        /// <summary>
        /// 隐藏人数
        /// </summary>
        public bool IsHidePeopleNum { get; set; }
        /// <summary>
        /// 是否开启点菜
        /// </summary>
        public bool IsOrderDishes { get; set; }
        /// <summary>
        /// 排号人数限制
        /// </summary>
        public List<int> LineUpPeopleCount { get; set; }
        /// <summary>
        /// 预定人数限制
        /// </summary>
        public List<int> BookPeopleCount { get; set; }

        /// <summary>
        /// Vip隐藏人数
        /// </summary>
        public bool IsVipHidePeopleNum { get; set; }

        /// <summary>
        /// Vip排号人数限制
        /// </summary>
        public List<int> VipLineUpPeopleCount { get; set; }

        public ShopCateringConfig()
        {
            QueueUpQualification = new Qualification { CardQualification = new List<Card>() };
            QueueUpBonusSetting = new BonusQualification();

            VIPQueueUpQualification = new Qualification { CardQualification = new List<Card>() };
            VIPQueueUpBonusSetting = new BonusQualification();


            BookQualification = new Qualification { CardQualification = new List<Card>() };
            BookBonusSetting = new BonusQualification();
        }
    }

    public class Qualification
    {
        public bool HasQualification { get; set; }
        public bool HasMobile { get; set; }

        public bool IsAllCardGrade { get; set; }
        public List<Card> CardQualification { get; set; }

        public Qualification()
        {
            CardQualification = new List<Card>();
        }
    }
    /// <summary>
    /// 会员等级限制
    /// </summary>
    public class Card
    {
        /// <summary>
        /// 卡ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 卡名称
        /// </summary>
        public string Name { get; set; }
    }

    public class BonusQualification
    {
        /// <summary>
        /// 是否扣减积分
        /// </summary>
        public bool IsNeedBonus { get; set; }
        /// <summary>
        /// 需要的积分
        /// </summary>
        public double? Bonus { get; set; }
        /// <summary>
        /// 是否退还积分如果提前取消
        /// </summary>
        public bool IsRevertBonusIfCancel { get; set; }
    }
}
