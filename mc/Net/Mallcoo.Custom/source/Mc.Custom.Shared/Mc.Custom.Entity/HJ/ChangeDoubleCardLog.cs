using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.HJ
{
    public class ChangeDoubleCardLog : LBaseMPEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public virtual long UserId { get; set; }
        /// <summary>
        /// 会员卡id
        /// </summary>
        public virtual long CardId { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public virtual string CardNo { get; set; }
        /// <summary>
        /// 卡名称
        /// </summary>
        public virtual string CardName { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public virtual string UserName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public virtual string Mobile { get; set; }
        /// <summary>
        /// 操作类型
        /// 0：解绑
        /// 1：绑定
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperateTime { get; set; }
        /// <summary>
        /// 宜家给荟聚的新会员
        /// </summary>
        public string YJToHJ { get; set; }
        /// <summary>
        /// 荟聚给宜家的新会员
        /// </summary>
        public string HJToYJ { get; set; }
        /// <summary>
        ///会员开卡时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OpenCardTime { get; set; }
        /// <summary>
        /// 是否是新会员
        /// </summary>
        public string IsNew { get; set; }

        /// <summary>
        /// 开放平台AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 开放平台App名称
        /// </summary>
        public string AppName { get; set; }
    }

    public class ChangeDoubleCardLogV2: ChangeDoubleCardLog { }
}
