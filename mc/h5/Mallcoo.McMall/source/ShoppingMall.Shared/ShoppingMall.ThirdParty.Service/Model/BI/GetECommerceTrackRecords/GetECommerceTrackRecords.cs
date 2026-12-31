using ShoppingMall.ThirdParty.Service.Model.JD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.BI
{
    /// <summary>
    /// ProjectID和MallID选一必填，OrderID必填
    /// </summary>
    public class GetECommerceTrackRecordsRequest : BaseRequest
    {
        /// <summary>
        /// // 项目ID
        /// </summary>
        public long ProjectID { get; set; }

        /// <summary>
        ///  商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///  订单号
        /// </summary>
        public string OrderID { get; set; }

        /// <summary>
        /// 入参检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            if (this.ProjectID == 0 && this.MallID == 0)
            {
                return false;
            }

            if (string.IsNullOrEmpty(this.OrderID))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 回参特殊处理
        /// </summary>
        /// <param name="JsonResponse"></param>
        /// <returns></returns>
        public override string DisposeResponseContent(string JsonResponse)
        {
            return JsonResponse;
        }
    }

    /// <summary>
    /// 返回模型DTO
    /// </summary>
    public class GetECommerceTrackRecordsResponse
    {
        /// <summary>
        /// true 成功 false 失败
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 响应码
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 追溯记录
        /// </summary>
        public List<ECommerceTrackRecord> Data { get; set; } 
    }

    /// <summary>
    /// 电商购买事件资源追溯
    /// </summary>
    public class ECommerceTrackRecord
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long ProjectId { get; set; }

        /// <summary>
        /// 项目名称
        /// </summary>
        public string ProjectName { get; set; }

        /// <summary>
        /// 用户注册ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string UserCardId { get; set; }

        /// <summary>
        /// 会员卡级
        /// </summary>
        public string UserCardLevelName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 计划ID
        /// </summary>
        public long PlanId { get; set; }

        /// <summary>
        /// 计划名称
        /// </summary>
        public string PlanName { get; set; }

        /// <summary>
        /// 事件类型：电商商品购买[ECommercePurchase]
        /// </summary>
        public string EventType { get; set; }

        /// <summary>
        /// 计划选择的资源: 卡券[coupon] 短信[sms] 微信[wechat] 积分[integral] 多倍积分[pointsTimes] 满赠机会[bonusChance] 抽奖机会[lotteryChance] APP消息[appMsg] 微信图文[wechatMedia]
        /// </summary>
        public string[] PlanSelectedResources { get; set; }

        /// <summary>
        /// 消费总金额
        /// </summary>
        public double ConsumeTotalAmount { get; set; }

        /// <summary>
        /// 消费总积分
        /// </summary>
        public double ConsumeTotalPoints { get; set; }

        /// <summary>
        /// 相关事件记录
        /// </summary>
        public List<ECommerceEventRecord> EventRecords { get; set; }

        /// <summary>
        /// 券资源
        /// </summary>
        public List<ECommerceCouponTrack> Coupons { get; set; }

        /// <summary>
        /// 抽奖机会
        /// </summary>
        public ECommerceLotteryChanceTrack LotteryChance { get; set; }

        /// <summary>
        /// 发放积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 发布积分批次号
        /// </summary>
        public string BonusBatch { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 当前触发的EventTime时间
        /// </summary>
        public DateTime EventTime { get; set; }

        /// <summary>
        /// 当前触发的RealEventTime时间
        /// </summary>
        public DateTime RealEventTime { get; set; }

    }

    /// <summary>
    /// 电商购买事件记录
    /// </summary>
    public class ECommerceEventRecord
    {
        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 真实消费时间
        /// </summary>
        public DateTime RealEventTime { get; set; }

        /// <summary>
        /// MQ触发时间
        /// </summary>
        public DateTime EventTime { get; set; }

        /// <summary>
        /// 店铺名
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        public string TotalPrice { get; set; }

        /// <summary>
        /// 总积分
        /// </summary>
        public string TotalPoint { get; set; }

        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeID { get; set; }
    }

    /// <summary>
    /// 电商资源追溯-券
    /// </summary>
    public class ECommerceCouponTrack
    {
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CouponId { get; set; }

        /// <summary>
        /// 券规则编号 ex:KQ10166201808150001
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券规则名称 ex:5元停车券
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 成功数量
        /// </summary>
        public int SuccessCount { get; set; }

        /// <summary>
        /// 失败数量
        /// </summary>
        public int FailureCount { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 批次ID
        /// </summary>
        public string BatchID { get; set; }
    }

    /// <summary>
    /// 电商资源追溯-抽奖机会
    /// </summary>
    public class ECommerceLotteryChanceTrack
    {
        /// <summary>
        /// 抽奖ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 活动有效期
        /// </summary>
        public DateTime DisplayTimeBegin { get; set; }
        /// <summary>
        /// 展示期限
        /// </summary>
        public DateTime DisplayTimeEnd { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; }
    }
}
