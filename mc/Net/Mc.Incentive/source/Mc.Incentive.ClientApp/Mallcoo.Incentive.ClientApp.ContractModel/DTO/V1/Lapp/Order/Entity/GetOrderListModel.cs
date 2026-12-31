using Mc.Incentive.Entity;
using Mc.Incentive.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Order
{
    /// <summary>
    /// 满赠参与记录返回实体
    /// </summary>
    public class GetOrderListModel
    {
        /// <summary>
        /// 满赠参与记录表主键ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 满赠基础规则名称
        /// </summary>
        public string IBRName { get; set; }

        /// <summary>
        /// 满赠详细规则名称
        /// </summary>
        public string IARName { get; set; }

        /// <summary>
        /// 满赠参与时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        #region 参与条件

        /// <summary>
        /// 消费金额【消费金额大于等于XX元】
        /// </summary>
        public double ConsumeMoney { get; set; }

        /// <summary>
        /// 消费积分【消费积分大于等于XX】
        /// </summary>
        public double ConsumeScore { get; set; }

        /// <summary>
        /// 消费笔数【消费笔数大于等于XX笔】
        /// </summary>
        public int ConsumeNumber { get; set; }

        #endregion

        #region 规则设置

        #region 计算规则

        /// <summary>
        /// 活动期间累计消费
        /// </summary>
        public bool IsActivityHeapConsume { get; set; }

        /// <summary>
        /// 每日累计消费
        /// </summary>
        public bool IsEverydayHeapConsume { get; set; }

        /// <summary>
        /// 单笔消费
        /// </summary>
        public bool IsSingleConsume { get; set; }

        #endregion

        #region 参与时段

        /// <summary>
        /// 参与时段(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public List<int> WeekList { get; set; }

        /// <summary>
        /// 星期的组合中文描述
        /// </summary>
        public string WeekDesc { get; set; }

        /// <summary>
        /// 是否设置每日参与时段
        /// </summary>
        public bool IsSetDPTList { get; set; }

        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<DailyPartTime> DPTList { get; set; }

        /// <summary>
        /// 每日可用时段的组合中文描述
        /// </summary>
        public string DPTDesc { get; set; }

        #endregion

        #region 计算方式

        /// <summary>
        /// 按消费额度
        /// </summary>
        public bool IsConsumeQuota { get; set; }

        /// <summary>
        /// 按消费金额
        /// </summary>
        public bool IsConsumeMoney { get; set; }

        /// <summary>
        /// 按消费积分
        /// </summary>
        public bool IsConsumeScore { get; set; }

        /// <summary>
        /// 按消费笔数
        /// </summary>
        public bool IsConsumeNumber { get; set; }

        #endregion

        #endregion

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStateType OrderState { get; set; }

        /// <summary>
        /// 订单状态-描述
        /// </summary>
        public string OrderStateDesc { get; set; }

    }
    public class GetOrderListResponse : LappResponse<List<GetOrderListModel>> { }
}
