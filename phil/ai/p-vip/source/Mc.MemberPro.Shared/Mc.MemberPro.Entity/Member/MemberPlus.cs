using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Raven.Data.Entity;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 付费会员表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberPlus : BaseMallEntity
    {
        #region 用户会员信息
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        public string IDNumber { get; set; }

        /// <summary>
        /// 真实姓名（与“身份证号”对应）
        /// </summary>
        public string RealName { get; set; }
        #endregion

        /// <summary>
        /// 付费会员状态
        /// </summary>
        public MemberPlusStatus MemberPlusStatus { get; set; }

        /// <summary>
        /// 生效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 到期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 首次购买时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FirstBuyTime { get; set; }

        /// <summary>
        /// 卡级ID
        /// </summary>
        public long CardLevelID { get; set; }

        public MemberPlus()
        {
            Status = 1;
            CreateTime = DateTime.Now;
        }
    }
}
