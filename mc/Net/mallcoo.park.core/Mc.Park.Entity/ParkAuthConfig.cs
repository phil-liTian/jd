using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 车场高级配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ParkAuthConfig : IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 是否支持免密支付
        /// </summary>
        public bool IsSupportNoPwdPay { get; set; }

        /// <summary>
        /// 是否只有绑定车辆才能使用无感支付，默认关闭
        /// </summary>
        public bool IsOnlyBind { get; set; }

        /// <summary>
        /// 认证渠道集合
        /// </summary>
        public List<AuthChannel> AuthChannels { get; set; }

        /// <summary>
        /// 是否支持权益支付
        /// </summary>
        public bool IsSupportRightsPay { get; set; }

        /// <summary>
        /// 免费支付失败权益是否回滚
        /// </summary>
        public bool RightIsRefundWhenNoPwdPay { get; set; }

        /// <summary>
        /// 是否开启入场通知
        /// </summary>
        public bool IsEnterNotify { get; set; } = true;

        /// <summary>
        /// 是否开启出场通知
        /// </summary>
        public bool IsExitNotify { get; set; } = true;

        /// <summary>
        /// 是否开启【只有当前会员绑定的车辆】才可以使用权益支付
        /// </summary>
        public bool IsRightsUsedOnlyByMember { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        public ParkAuthConfig()
        {
            CreateTime = DateTime.Now;
            AuthChannels = new List<AuthChannel>();
            IsRightsUsedOnlyByMember = false;
            IsOnlyBind = false;
        }
    }
}
