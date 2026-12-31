using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel
{
    public class MQ_Sub_BonusHistoryUser
    {
        /// <summary>
        /// 交易金额
        /// </summary>
        public double? Amount { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long SubGroupID { get; set; }
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///历史总积分(异步加积分该值无效)
        /// </summary>
        public double TotalBonus { get; set; }
        /// <summary>
        /// 当前可用积分(异步加积分该值无效)
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 本次获取积分
        /// </summary>
        public double GetBonus { get; set; }
        /// <summary>
        ///用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        ///积分动作
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 积分时间（产生积分业务的时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? BonusTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNO { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        /// 会员卡当前卡等级ID(积分前会员等级)
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary> 
        /// 描述
        /// </summary>
        public string Desc { get; set; }
    }
}
