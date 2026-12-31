using Mallcoo.LiteApp.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity.Control
{
    [BsonIgnoreExtraElements]
    public class PermissionControl : BaseEntity, IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 控制类型
        /// </summary>
        public List<MiniAppEventType> EventType { get; set; }

        /// <summary>
        /// 小程序Id
        /// </summary>
        public long MiniAppId { get; set; }

        /// <summary>
        /// 小程序类型：1、微信小程序，2、支付宝、3、云闪付
        /// </summary>
        public int MiniAppType { get; set; }

        /// <summary>
        /// 用户列表 （根据账号名）
        /// </summary>
        public List<string> Users { get; set; }
        /// <summary>
        /// 枚举
        /// </summary>
        public PermissionControl()
        {
            Users = new List<string>();
            EventType = new List<MiniAppEventType>();
        }
    }
}
