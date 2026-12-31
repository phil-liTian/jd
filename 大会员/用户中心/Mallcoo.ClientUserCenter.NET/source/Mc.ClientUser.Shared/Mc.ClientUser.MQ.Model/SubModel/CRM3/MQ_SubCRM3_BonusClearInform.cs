using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel
{
    /// <summary>
    /// 积分清零提醒
    /// </summary>
    public class MQ_SubCRM3_BonusClearInform
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupID { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        public long projectId { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardNo { get; set; }
        /// 当前积分
        /// </summary>
        public double currentBonus { get; set; }
        /// <summary>
        /// 变动积分
        /// </summary>
        public double changeBonus { get; set; }
        /// <summary>
        /// 变动时间
        /// </summary>
        public string changeTime { get; set; }
        /// <summary>
        /// 积分事件
        /// </summary>
        public int bonusEvent { get; set; }
        /// <summary>
        /// 消息发送时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? sendTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }
    }
}
