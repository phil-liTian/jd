using Mc.Incentive.Entity;
using Mc.Incentive.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.ContractModel
{
    /// <summary>
    /// 查询参与详细记录返回
    /// </summary>
    public class SelOrderResponseModel
    {
        /// <summary>
        /// 是否集团参与记录
        /// </summary>
        /// <returns></returns>
        public bool IsGroup() => LevelType == LevelType.Group;

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        
        /// <summary>
        /// 满赠订单ID
        /// </summary>
        public long OrderID { get; set; }
        
        /// <summary>
        /// 满赠基础规则ID
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 是否全都都是发放成功
        /// </summary>
        public bool IsAllSuccess { get; set; }

        /// <summary>
        /// 基础规则名称
        /// </summary>
        public string IBRIDName { get; set; }

        /// <summary>
        /// 高级规则名称
        /// </summary>
        public long IARID { get; set; }

        /// <summary>
        /// 高级规则名称
        /// </summary>
        public string IARName { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 参与时间
        /// </summary>
        public DateTime JoinTime { get; set; }

        /// <summary>
        /// 满赠高级规则发放数量（代表领取啦几份满赠）
        /// </summary>
        public int SendIARCount { get; set; }

        /// <summary>
        /// 赠品内容
        /// </summary>
        public OrderItemContent Content { get; set; }

        /// <summary>
        /// 发送状态
        /// </summary>
        public OrderSendStateType SendState { get; set; }

        /// <summary>
        /// 子项数据(按组计算)
        /// </summary>
        public List<SelOrderItem> OrderItemList { get; set; }
        
        /// <summary>
        /// 所属层级
        /// </summary>
        public LevelType LevelType { get; set; }

        /// <summary>
        /// 消费小票
        /// </summary>
        public List<SmallTicket> SmallTicketList { get; set; }
    }

    /// <summary>
    /// 赠品内容
    /// </summary>
    public class OrderItemContent
    {
        /// <summary>
        /// 积分
        /// </summary>
        public string ScoreDesc { get; set; }

        /// <summary>
        /// 抽奖
        /// </summary>
        public string LotteryDesc { get; set; }

        /// <summary>
        /// 券
        /// </summary>
        public string CouponDesc { get; set; }
    }

    /// <summary>
    /// 子项数据
    /// </summary>
    public class SelOrderItem
    {
        /// <summary>
        /// 发放的券
        /// </summary>
        public List<SendCoupon> SendCouponList { get; set; }

        /// <summary>
        /// 发放的抽奖机会
        /// </summary>
        public List<SendLottery> SendLotteryList { get; set; }

        /// <summary>
        /// 发放的积分
        /// </summary>
        public SendScore SendScore { get; set; }
    }

}
