using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    public class GetConsBonusSumResponse : ResponseModel<GetConsBonusSumModel>
    {

    }

    public class GetConsBonusSumModel
    {
        /// <summary>
        /// 积分金额汇总
        /// </summary>
        public decimal AmountSum;

        /// <summary>
        /// 获得积分汇总
        /// </summary>
        public decimal BonusSum;

        /// <summary>
        /// 积分金额汇总-年度
        /// </summary>
        public decimal AmountSumYear;

        /// <summary>
        /// 获得积分汇总-年度
        /// </summary>
        public decimal BonusSumYear;
    }

    public class GetConsBonusSumBatchRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public List<long> UserIDList { get; set; }
    }

    public class GetConsBonusSumBatchResponse : ResponseModel<List<GetConsBonusSumBatchModel>>
    {

    }

    public class GetConsBonusSumBatchModel
    {
        /// <summary>
        /// UserID
        /// </summary>
        public long UserID;

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo;

        /// <summary>
        /// 当前积分值
        /// </summary>
        public decimal CurrentBonus;

        /// <summary>
        /// 积分金额汇总
        /// </summary>
        public decimal AmountSum;

        /// <summary>
        /// 获得积分汇总
        /// </summary>
        public decimal BonusSum;

        /// <summary>
        /// 累计消费金额(退货后剩余)汇总
        /// </summary>
        public decimal RealAmountSum;

        /// <summary>
        /// 累计积分值(累计可退)汇总
        /// </summary>
        public decimal RealBonusSum;
    }


}
