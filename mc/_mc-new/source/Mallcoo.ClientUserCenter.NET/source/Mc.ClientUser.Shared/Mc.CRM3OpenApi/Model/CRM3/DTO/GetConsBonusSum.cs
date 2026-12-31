using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 查询消费积分汇总 入参
    /// </summary>
    public class GetConsBonusSumRequest : BaseRequest
    {
        public long projectId { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardNo { get; set; }

        /// <summary>
        /// 起始交易时间
        /// </summary>
        public DateTime? tradeTimeStart { get; set; }

        /// <summary>
        /// 截止交易时间
        /// </summary>
        public DateTime? tradeTimeEnd { get; set; }


        public GetConsBonusSumRequest()
        {
        }
    }

    /// <summary>
    /// 查询消费积分汇总 出参
    /// </summary>
    public class GetConsBonusSumDTO
    {
        /// <summary>
        /// 积分金额汇总
        /// </summary>
        public decimal amountSum;

        /// <summary>
        /// 获得积分汇总
        /// </summary>
        public decimal bonusSum;

        /// <summary>
        /// 累计消费金额(退货后剩余)汇总
        /// </summary>
        public decimal realAmountSum;

        /// <summary>
        /// 累计积分值(累计可退)汇总
        /// </summary>
        public decimal realBonusSum;

    }


    /// <summary>
    /// 查询消费积分汇总 入参
    /// </summary>
    public class GetConsBonusSumBatchRequest : BaseRequest
    {
        public long projectId { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public List<string> cardNoList { get; set; }

        public GetConsBonusSumBatchRequest()
        {
        }
    }

    /// <summary>
    /// 查询消费积分汇总 出参
    /// </summary>
    public class GetConsBonusSumBatchDTO
    {
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardNo;

        /// <summary>
        /// 当前积分值
        /// </summary>
        public decimal currentBonus;

        /// <summary>
        /// 积分金额汇总
        /// </summary>
        public decimal amountSum;

        /// <summary>
        /// 获得积分汇总
        /// </summary>
        public decimal bonusSum;

        /// <summary>
        /// 累计消费金额(退货后剩余)汇总
        /// </summary>
        public decimal realAmountSum;

        /// <summary>
        /// 累计积分值(累计可退)汇总
        /// </summary>
        public decimal realBonusSum;

    }
}
