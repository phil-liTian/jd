using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XMJZ
{
    /// <summary>
    /// 积分超上限冻结会员状态消息报文
    /// </summary>
    public class MQBonusLimitRequest: BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        /// 本次触发值(积分Or次数)
        /// </summary>
        public string Value { get; set; }
        /// <summary>
        /// 规则值(积分Or次数)
        /// </summary>
        public string RuleValue { get; set; }
        /// <summary>
        /// 触发积分上限类型(0:全部，1:消费积分，4:积分调整，10:新用户奖励积分，7:签到奖励积分，12:完善个人资料奖励，6:抽奖发放积分等)积分动作枚举
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 当前积分类型(本笔)积分动作枚举
        /// </summary>
        public BonusAction CurBonusAction { get; set; }
        /// <summary>
        /// 积分上限场景类型(1:商场，2:商户)
        /// </summary>
        public int BonusLimitSceneType { get; set; }
        /// <summary>
        /// 积分上限对象类型(1:商场Or商户，2:个人)
        /// </summary>
        public int BonusLimitObjType { get; set; }
        /// <summary>
        /// 积分上限动作类型(1:积分，2:次数)
        /// </summary>
        public int BonusLimitActionType { get; set; }
        /// <summary>
        /// 时间类型(1:每天，2:每月)
        /// </summary>
        public int BonusLimitTimeType { get; set; }
        /// <summary>
        /// 描述(超上线原因)
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
    public class MQBonusLimitRequestSub : MQBonusLimitRequest
    {
        /// <summary>
        /// MallType
        /// </summary>
        public string MallType { get; set; }
    }
    /// <summary>
    /// 积分操作行为
    /// </summary>
    public enum BonusAction
    {
        /// <summary>
        /// 总积分
        /// </summary>
        [Description("总积分")]
        BonusSum = 0,

        /// <summary>
        /// 消费积分
        /// </summary>
        [Description("消费积分")]
        Cost = 1,
        /// <summary>
        /// 小票扫码积分
        /// </summary>
        [Description("小票扫码积分")]
        CostScan = 2,
        /// <summary>
        /// 小票拍照积分
        /// </summary>
        [Description("小票拍照积分")]
        CostPhotograph = 3,

        /// <summary>
        /// 手动调整
        /// </summary>
        [Description("手动调整")]
        Manual = 4,
        /// <summary>
        /// 游戏发放积分
        /// </summary>
        [Description("游戏发放积分")]
        Game = 5,
        /// <summary>
        /// 抽奖发放积分
        /// </summary>
        [Description("抽奖发放积分")]
        Lottery = 6,
        /// <summary>
        /// 签到发放积分
        /// </summary>
        [Description("签到发放积分")]
        SignIn = 7,
        /// <summary>
        /// 参与活动发放积分
        /// </summary>
        [Description("参与活动发放积分")]
        Activity = 8,
        /// <summary>
        /// 参与团购发放积分
        /// </summary>
        [Description("参与团购发放积分")]
        Groupon = 9,
        /// <summary>
        /// 新用户奖励积分
        /// </summary>
        [Description("新用户奖励积分")]
        NewUser = 10,
        /// <summary>
        /// 手机验证奖励
        /// </summary>
        [Description("手机验证奖励")]
        MobileVeryCode = 11,
        /// <summary>
        /// 完善个人资料
        /// </summary>
        [Description("完善个人资料")]
        PersonInfo = 12,
        /// <summary>
        /// 回答问卷
        /// </summary>
        [Description("回答问卷")]
        Question = 13,
        /// <summary>
        /// 在线订座
        /// </summary>
        [Obsolete("此枚举废弃")]
        [Description("在线订座")]
        ReserveSeat = 14,
        /// <summary>
        /// 在线点菜
        /// </summary>
        [Obsolete("此枚举废弃")]
        [Description("在线点菜")]
        Order = 15,

        /// <summary>
        /// 排号奖励
        /// </summary>
        [Obsolete("此枚举废弃")]
        [Description("排号奖励")]
        LineUp = 16,

        /// <summary>
        /// 发表评论
        /// </summary>
        [Description("发表评论")]
        Comment = 17,
        ///<summary>
        /// 使用优惠券
        /// </summary>
        [Description("使用优惠券")]
        UseCoupon = 18,
        ///<summary>
        /// 使用团购券
        /// </summary>
        [Description("使用团购券")]
        UseGrouponCoupon = 19,
        /// <summary>
        /// 客服台积分
        /// </summary>
        //[Description("客服台积分")]
        // CustomerServicePlatform = 20,
        /// <summary>
        ///礼品返还
        /// </summary>
        [Description("礼品返还")]
        GiftReturn = 21,
        /// <summary>
        /// 满赠赠送积分
        /// </summary>
        [Description("满赠赠送积分")]
        FullGift = 22,
        /// <summary>
        /// 促销奖励
        /// </summary>
        [Description("促销奖励")]
        PromotionReward = 23,
        /// <summary>
        /// 会员权益
        /// </summary>
        [Description("会员权益")]
        MemberRights = 24,
        /// <summary>
        /// 任务奖励
        /// </summary>
        [Description("任务奖励")]
        TaskReward = 25,
        /// <summary>
        /// 签到积分(第三方)
        /// </summary>
        [Description("第三方签到积分")]
        SignIn_ForOther = 26,
        /// <summary>
        /// 
        /// </summary>
        //Product=19,
        ///
        ///Merger会员卡
        ///
        [Description("微信合并会员卡")]
        MergeMallCard = 100,

        #region 减积分动作
        /// <summary>
        /// 礼品兑换，减积分
        /// </summary>
        [Description("礼品兑换")]
        Gift_Redu = 1000,
        /// <summary>
        /// 积分抵商品
        /// </summary>
        [Description("积分抵商品")]
        Product_Redu = 1001,
        /// <summary>
        /// 积分参加活动
        /// </summary>
        [Description("活动扣积分")]
        Activity_Redu = 1002,
        /// <summary>
        /// 积分游戏
        /// </summary>
        [Description("积分游戏")]
        Game_Redu = 1003,

        /// <summary>
        /// 积分换停车券
        /// </summary>
        [Description("积分换停车券")]
        ParkCoupon_Redu = 1004,

        /// <summary>
        /// 积分换现金券
        /// </summary>
        [Description("积分换现金券")]
        CashCoupon_Redu = 1005,

        /// <summary>
        /// 积分换电影票
        /// </summary>
        [Description("积分换电影票")]
        MovieTicket_Redu = 1006,

        /// <summary>
        /// 畅销商品预定
        /// </summary>
        [Description("畅销商品预定")]
        ProductReservation_Redu = 1007,

        /// <summary>
        /// 服务预定
        /// </summary>
        [Description("服务预定")]
        ServiceReservation_Redu = 1008,

        /// <summary>
        /// 积分抵停车费
        /// </summary>
        [Description("积分抵停车费")]
        ParkFee_Redu = 1009,
        /// <summary>
        /// 积分抵团购
        /// </summary>
        [Description("积分抵团购")]
        Groupon_Redu = 1010,

        /// <summary>
        /// 竞拍
        /// </summary>
        [Description("竞拍")]
        Auction_Redu = 1011,

        ///<summary>
        /// 抽奖积分兑换
        /// </summary>
        [Description("抽奖积分兑换")]
        Lottery_Redu = 1022,
        /// <summary>
        /// 积分清零
        /// </summary>
        [Description("积分清零")]
        BonusClear_Redu = 1023,

        /// <summary>
        /// 满赠扣除积分
        /// </summary>
        [Description("满赠扣除积分")]
        FullGift_Redu = 1024,
        /// <summary>
        /// 积分抵线下消费
        /// </summary>
        [Description("积分抵线下消费")]
        Cost_Rede = 1025,
        /// <summary>
        /// 订座扣减积分
        /// </summary>
        [Description("订座扣减积分")]
        ResBookingSeat_Redu = 1026,
        /// <summary>
        /// 排号扣减积分
        /// </summary>
        [Description("排号扣减积分")]
        ResQueue_Redu = 1027,
        /// <summary>
        /// 积分免密抵停车费
        /// </summary>
        [Description("积分免密抵停车费")]
        ParkFeeMianmi_Redu = 1028,
        /// <summary>
        /// 积分换现金券
        /// </summary>
        [Description("积分换券")]
        BonusCoupon_Redu = 1029,
        /// <summary>
        /// 天猫积分兑换
        /// </summary>
        [Description("天猫积分兑换")]
        Tmall_Redu = 1030,
        /// <summary>
        /// 预定车位
        /// </summary>
        [Description("预定车位")]
        BookParking = 1031,
        /// <summary>
        /// 积分延长预约车位
        /// </summary>
        [Description("延长预约车位")]
        BookParkingExtend = 1032,
        #endregion

        #region 业务返还积分
        /// <summary>
        /// 积分参加活动返还
        /// </summary>
        [Description("积分参加活动返还")]
        Activity_Redu_Return = 2100,
        /// <summary>
        /// 退货退积分
        /// </summary>
        [Description("退货退积分")]
        Cost_Return = 2101,
        /// <summary>
        /// 积分抵商品退还
        /// </summary>
        [Description("积分抵商品退还")]
        Product_Redu_Return = 2102,
        /// <summary>
        /// 满赠赠送退还积分
        /// </summary>
        [Description("满赠赠送退还积分")]
        FullGift_Return = 2103,
        /// <summary>
        /// 满赠扣除积分
        /// </summary>
        [Description("满赠扣除退还积分")]
        FullGift_Redu_Return = 2104,
        /// <summary>
        /// 餐饮订座减积分退还
        /// </summary>
        [Description("订座退积分")]
        ResBookingSeat_Redu_Return = 2105,
        /// <summary>
        /// 餐饮排号减积分退还
        /// </summary>
        [Description("排号退积分")]
        ResQueue_Redu_Return = 2106,
        /// <summary>
        /// 积分抵停车费退还
        /// </summary>
        [Description("积分抵停车费退还")]
        ParkFee_Redu_Return = 2017,
        /// <summary>
        /// 积分免密抵停车费退还
        /// </summary>
        [Description("积分免密抵停车费退还")]
        ParkFeeMianmi_Redu_Return = 2018,
        /// <summary>
        /// 天猫积分兑换退还
        /// </summary>
        [Description("天猫积分兑换退还")]
        Tmall_Redu_Return = 2019,
        /// <summary>
        /// 积分换电影票退还
        /// </summary>
        [Description("积分换电影票退还")]
        MovieTicket_Redu_Return = 2020,
        /// <summary>
        /// 预定车位退还
        /// </summary>
        [Description("预定车位退还")]
        BookParking_Return = 2021,
        /// <summary>
        /// 积分延长预约车位退还
        /// </summary>
        [Description("积分延长预约车位退还")]
        BookParkingExtend_Return = 2022,
        /// <summary>
        /// 积分抵团购退还
        /// </summary>
        [Description("积分抵团购退还")]
        Groupon_Redu_Return = 2023,
        /// <summary>
        /// 促销奖励退还
        /// </summary>
        [Description("促销奖励退还")]
        PromotionReward_Return = 2024,
        #endregion
        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        Others = 2000,
        /// <summary>
        /// 线下积分
        /// </summary>
        [Description("线下积分")]
        OffLine = 2001,

    }
}
