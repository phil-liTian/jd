using Mc.Invite.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Service.ContractModel.Invite
{
    public class InvitingActivityResponse : ResponseModel<InvitingActivityModel>
    {
    }

    public class InvitingActivityModel {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 活动编码
        /// </summary>
        public string ActivityNo { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public InviteStatus Status { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 邀请活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 详情
        /// </summary>
        public string InviteDetail { get; set; }

        /// <summary>
        /// 奖励规则
        /// </summary>
        public string RewardRule { get; set; }

        /// <summary>
        /// 奖励说明
        /// </summary>
        public string RewardNote { get; set; }

        /// <summary>
        /// 分享内容
        /// </summary>
        public ShareContentModel ShareContent { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 微信分享内容
        /// </summary>
        public ShareContentModel UserShareContent { get; set; }

        /// <summary>
        /// 好友助力落地页设置
        /// </summary>
        public ShareContentModel FriendShareContent { get; set; }

        #region 标准邀请新增字段
        /// <summary>
        /// 邀请活动 头图
        /// </summary>
        public string Photo { get; set; }


        /// <summary>
        /// 邀请活动类型 //增加邀新企微 类型
        /// </summary>
        public InviteActivityType ActivityType { get; set; }

        #region 企微配置20230606
        /// <summary>
        ///企微二维码配置Id
        /// </summary>
        public long? BusinessConfigId { get; set; }
        /// <summary>
        /// 业务编码
        /// </summary>
        public int? BusinessCode { get; set; }
        /// <summary>
        /// 企微邀新数量是否包含本身
        /// </summary>
        public bool? ItSelf { get; set; }
        #endregion

        #endregion

        #region 邀请阶梯奖励规则
        /// <summary>
        /// 邀请阶梯奖励规则
        /// </summary>
        public List<InviteActivityRewardRuleModel> InviteRewardRuleList { get; set; }
        #endregion

        /// <summary>
        /// 整个活动券都已经发完了
        /// </summary>
        public bool IsOver { get; set; }
    }
    /// <summary>
    /// 分享内容
    /// </summary>
    public class ShareContentModel {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 海报
        /// </summary>
        public string Poster { get; set; }
    }


    /// <summary>
    /// 邀请阶段奖励规则
    /// </summary>
    public class InviteActivityRewardRuleModel
    {
        /// <summary>
        /// 阶梯邀请奖励规则编号
        /// </summary>
        public string InviteRewardRuleNo { get; set; }
        /// <summary>
        /// 是否奖励积分
        /// </summary>
        public bool IsRewardBonus { get; set; }

        /// <summary>
        /// 奖励积分数
        /// </summary>
        public int RewardBonus { get; set; }

        /// <summary>
        /// 是否奖励券
        /// </summary>
        public bool IsRewardCoupon { get; set; }

        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<PutInCoupon> CouponRuleList { get; set; }

        /// <summary>
        /// 奖励游戏机会
        /// </summary>
        public bool IsRewardGame { get; set; }

        /// <summary>
        /// 游戏
        /// </summary>
        public List<RewardGame> RewardGameList { get; set; }

        /// <summary>
        /// 是否有团购机会
        /// </summary>
        public bool IsRewardTuan { get; set; }

        /// <summary>
        /// 团购
        /// </summary>
        public List<Tuan> RewardTuanList { get; set; }

        /// <summary>
        /// 是否有满赠机会
        /// </summary>
        public bool IsRewardManZeng { get; set; }

        /// <summary>
        /// 满赠
        /// </summary>
        public List<ManZeng> RewardManZengList { get; set; }

        /// <summary>
        /// 邀请次数
        /// </summary>
        public int InvitingCount { get; set; }

        /// <summary>
        /// 奖励上限
        /// </summary>
        public int RewardUpperLimit { get; set; }

        /// <summary>
        /// 券奖励完了
        /// </summary>
        public bool IsOver { get; set; }

    }
    /// <summary>
    /// 奖励游戏
    /// </summary>
    public class RewardGame
    {
        /// <summary>
        /// 游戏编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 游戏类型
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 游戏名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 有效期-开始
        /// </summary>
        public DateTime EStartTime { get; set; }

        /// <summary>
        /// 有效期-结束
        /// </summary>
        public DateTime EEndTime { get; set; }

        /// <summary>
        /// 机会数
        /// </summary>
        public int RewardCount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 游戏地址
        /// </summary>
        public string Url { get; set; }
    }

    /// <summary>
    /// 投放券
    /// </summary>
    public class PutInCoupon
    {
        ///// <summary>
        ///// 券投放ID
        ///// </summary>
        //public long PutID { get; set; }

        ///// <summary>
        ///// 券编码
        ///// </summary>
        //public long RuleID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        ///// <summary>
        ///// 库存
        ///// </summary>
        //public int StoreCount { get; set; }

        ///// <summary>
        ///// 可用
        ///// </summary>
        //public int StoreOverCount { get; set; }

        ///// <summary>
        ///// 投放量
        ///// </summary>
        //public int PutInCount { get; set; }

        /// <summary>
        /// 剩余量
        /// </summary>
        public int RemainCount { get; set; }

        /// <summary>
        /// 派发数量
        /// </summary>
        public int RewardCount { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string YXQ { get; set; }
    }

    public class Tuan
    {
        /// <summary>
        /// 营销活动id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 活动规则
        /// </summary>
        public int Type { get; set; }
        public string txtType { get; set; }
        /// <summary>
        /// 活动标签
        /// </summary>
        public string TagName { get; set; }
        /// <summary>
        /// 活动商品数
        /// </summary>
        public string GoodsNumber { get; set; }
        /// <summary>
        /// 奖励数量
        /// </summary>
        public int Count { get; set; }
    }
    public class ManZeng
    {
        /// <summary>
        /// 奖励数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 启用时间
        /// </summary>
        public string txtEnableTime { get; set; }
        /// <summary>
        /// 显示时间
        /// </summary>
        public string txtShowTime { get; set; }
        /// <summary>
        /// 满赠活动id
        /// </summary>
        public int IBRID { get; set; }
        /// <summary>
        /// 满赠活动名称
        /// </summary>
        public string IBRName { get; set; }
        /// <summary>
        /// 是否支持额外参与机会
        /// </summary>
        public string IsExtraChance { get; set; }
        /// <summary>
        /// 计算规则描述
        /// </summary>
        public string CalcuRuleDesc { get; set; }
        /// <summary>
        /// 计算方式描述
        /// </summary>
        public string CalcuWayDesc { get; set; }
        /// <summary>
        /// 启用时间【开始】
        /// </summary>
        public string EnableBeginTime { get; set; }
        /// <summary>
        /// 启用时间【结束】
        /// </summary>
        public string EnableEndTime { get; set; }
        /// <summary>
        /// 展示时间【开始】
        /// </summary>
        public string ShowBeginTime { get; set; }
        /// <summary>
        /// 展示时间【结束】
        /// </summary>
        public string ShowEndTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }
        /// <summary>
        /// 对应子规则集合
        /// </summary>
        public List<GetRuleAdvancedListItem> GetRuleAdvancedList { get; set; }


    }

    public class GetRuleAdvancedListItem
    {
        /// <summary>
        /// 满赠子规则ID
        /// </summary>
        public int IARID { get; set; }
        /// <summary>
        /// 满赠子规则名称
        /// </summary>
        public string IARName { get; set; }
    }
}
