using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.AliPay
{
    [BsonIgnoreExtraElements]
    public class AliPayBonusClearSendMeassgeTask : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户中心ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string UserRefId { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// 当前积分
        /// </summary>
        public double CurrentBonus { get; set; }
        /// <summary>
        /// 变动积分
        /// </summary>
        public double ChangeBonus { get; set; }
        /// <summary>
        /// 变动时间
        /// </summary>
        public string ChangeTime { get; set; }
        /// <summary>
        /// 积分事件
        /// </summary>
        public int BonusEvent { get; set; }
        /// <summary>
        /// 消息发送时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? SendTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
}
