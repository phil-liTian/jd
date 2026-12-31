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
    public class MQ_Sub_BonusClearInform
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 子集团ID
        /// </summary>
        public long SubGroupID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// 当前积分
        /// </summary>
        public double CurScore { get; set; }
        /// <summary>
        /// 变动积分
        /// </summary>
        public double ChangeScore { get; set; }
        /// <summary>
        /// 变动时间
        /// </summary>
        public string ChangeTime { get; set; }
        /// <summary>
        /// 积分事件
        /// </summary>
        public int ScoreEvent { get; set; }

        /// <summary>
        /// 消息发送时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? SendTime { get; set; }

        /// <summary>
        /// 变更备注
        /// </summary>
        public string ChangeRemark { get; set; }
    }
}
