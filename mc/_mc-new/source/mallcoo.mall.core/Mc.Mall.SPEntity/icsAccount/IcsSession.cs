using Mc.Mall.Enum.Ics;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 智能客服账号会话
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IcsSession : BaseEntity
    {
        /// <summary>
        /// IcsAccountID
        /// </summary>
        public long IcsAccountID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 应用类型
        /// </summary>
        public AppType AppType { get; set; }

        /// <summary>
        /// 机器人类型
        /// </summary>
        public RobotType RobotType { get; set; }
        /// <summary>
        /// 会话地址
        /// </summary>
        public string SessionUrl { get; set; }
        /// <summary>
        /// 同步状态 0|同步中 1|成功 2|失败
        /// </summary>
        public int SyncStatus { get; set; }
        /// <summary>
        /// 同步错误信息
        /// </summary>
        public string SyncMsg { get; set; }
    }
}
