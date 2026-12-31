using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TGL
{
    /// <summary>
    /// 前滩太古里智能跑道贝塔用户绑定
    /// </summary>
    public class BetaUserBinging : LAPIUserinfoEntity
    {
        /// <summary>
        /// 用户openid
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 人脸ID
        /// </summary>
        public string FaceID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime CreateTime { get; set; }

        /// <summary>
        /// 是否绑定
        /// </summary>
        public bool IsBind { get; set; } = false;

        /// <summary>
        /// 绑定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime BindTime { get; set; }

        #region 新增用户信息

        /// <summary>
        /// 性别  1:男  2:女
        /// </summary>
        public int Gender { get; set; }

        /// <summary>
        /// 身高(单位：厘米)范围：50~260
        /// </summary>
        public int Height { get; set; }


        /// <summary>
        /// 体重 单位：公斤，范围：5~220
        /// </summary>
        public int Weight { get; set; }

        /// <summary>
        /// 年龄 范围：1~99
        /// </summary>
        public int Age { get; set; }

        /// <summary>
        /// 是否已完善信息
        /// </summary>
        public bool IsPerfect { get; set; } = false;

        /// <summary>
        /// 是否隐藏
        /// </summary>
        public bool IsHide { get; set; } = false;

        /// <summary>
        /// 绑定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime UpdateTime { get; set; }

        #endregion 新增用户信息
    }
}
