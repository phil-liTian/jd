using Mc.Custom.Enum.YDYun;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YDYun
{
    /// <summary>
    /// 用户勋章
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class UserMedal : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        #region 会员信息
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员卡ID
        /// </summary>
        public string CardID { get; set; }
        #endregion

        #region 勋章信息
        /// <summary>
        /// 勋章ID
        /// </summary>
        public long MedalID { get; set; }

        /// <summary>
        /// 勋章名称
        /// </summary>
        public string MedalName { get; set; }

        /// <summary>
        /// 勋章图标
        /// </summary>
        public string MedalIcon { get; set; }

        /// <summary>
        /// 勋章链接
        /// </summary>
        public string MedalUrl { get; set; }

        /// <summary>
        /// 勋章排序
        /// </summary>
        public int MedalOrder { get; set; }

        /// <summary>
        /// 勋章说明
        /// </summary>
        public string MedalDesc { get; set; }

        /// <summary>
        /// 徽章类别
        /// </summary>
        public MedalType MedalType { get; set; }

        /// <summary>
        /// 徽章计数
        /// </summary>
        public int Count { get; set; }
        #endregion

        /// <summary>
        /// 1：正常
        /// </summary>
        public int Status { get; set; } = 1;

        /// <summary>
        /// 获取时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Time { get; set; }
    }
}
