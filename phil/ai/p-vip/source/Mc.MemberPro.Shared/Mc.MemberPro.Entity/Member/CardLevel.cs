using Mc.MemberPro.Enum.Member;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 付费会员 卡等级
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CardLevel : BaseMallEntity
    {
        /// <summary>
        /// 卡等级名称
        /// </summary>
        public string CardLevelName { get; set; }

        /// <summary>
        /// 支持切换到的卡ID集合
        /// </summary>
        public string ExchangeCardList { get; set; }

        /// <summary>
        /// 切换等级补偿开关
        /// </summary>
        public bool IsExchangeCompensate { get; set; }

        /// <summary>
        /// 一年预计可省金额
        /// </summary>
        public double EstSavedMoney { get; set; }

        /// <summary>
        /// 卡杨图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 切换等级补偿列表
        /// </summary>
        public List<ExchangeCompensate> ExchangeCompensateList { get; set; }

        /// <summary>
        /// 权重（0-99999的正整数，权重数字越大，代表展示在越前面）
        /// </summary>
        public int Weight { get; set; }

        public CardLevel()
        {
            ExchangeCompensateList = new List<ExchangeCompensate>();
        }
    }

    /// <summary>
    /// 切换等级补偿
    /// </summary>
    [BsonIgnoreExtraElements]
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
