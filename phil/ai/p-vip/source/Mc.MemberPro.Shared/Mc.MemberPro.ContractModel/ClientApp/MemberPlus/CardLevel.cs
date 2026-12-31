using Mc.MemberPro.ContractModel.ClientApp.Public;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.MemberPro.Enum.Member;

namespace Mc.MemberPro.ContractModel.ClientApp.Public
{
    /// <summary>
    /// 付费会员卡等级
    /// </summary>
    public class CardLevel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 卡等级名称
        /// </summary>
        public string CardLevelName { get; set; }

        /// <summary>
        /// 一年预计可省金额
        /// </summary>
        public double EstSavedMoney { get; set; }

        /// <summary>
        /// 卡杨图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 切换等级补偿开关
        /// </summary>
        public bool IsExchangeCompensate { get; set; }

        /// <summary>
        /// 支持切换到的卡ID集合
        /// </summary>
        public string ExchangeCardList { get; set; }

        /// <summary>
        /// 切换等级补偿列表
        /// </summary>
        public List<ExchangeCompensate> ExchangeCompensateList { get; set; }
    }

    /// <summary>
    /// 付费会员卡等级[简]
    /// </summary>
    public class CardLevelShort
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 卡等级名称
        /// </summary>
        public string CardLevelName { get; set; }

        /// <summary>
        /// 一年预计可省金额
        /// </summary>
        public double EstSavedMoney { get; set; }

        /// <summary>
        /// 卡杨图片
        /// </summary>
        public string Photo { get; set; }
    }

    /// <summary>
    /// 切换等级补偿
    /// </summary>
    public class ExchangeCompensate
    {
        /// <summary>
        /// 补偿区间 左值
        /// </summary>
        public int StartDay { get; set; }

        /// <summary>
        /// 补偿区间 右值
        /// </summary>
        public int EndDay { get; set; }

        /// <summary>
        /// 补偿金额
        /// </summary>
        public Decimal Cash { get; set; }
    }
}
