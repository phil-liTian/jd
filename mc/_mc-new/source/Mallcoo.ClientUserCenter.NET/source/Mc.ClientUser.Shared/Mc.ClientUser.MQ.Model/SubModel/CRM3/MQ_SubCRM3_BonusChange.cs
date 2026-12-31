using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel.CRM3
{
    public class MQ_SubCRM3_BonusChange
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }
      
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        ///用户ID
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string refId { get; set; }
        /// <summary>
        ///积分动作
        /// </summary>
        public BonusAction bonusAction { get; set; }

        /// <summary>
        /// 本次获取积分（变更积分）
        /// </summary>
        public double updatedBonus { get; set; }

        /// <summary>
        ///变更后积分
        /// </summary>
        public double usableBonus { get; set; }

        /// <summary>
        /// 积分时间（产生积分业务的时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? changeTime { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string remark { get; set; }
        /// <summary>
        /// 业务来源ID
        /// </summary>
        public string businessSourceId { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string businessSourceData { get; set; }
        /// <summary>
        /// 会员卡当前卡等级ID(积分前会员等级)
        /// </summary>
        public long cardTypeId { get; set; }

    }
}
