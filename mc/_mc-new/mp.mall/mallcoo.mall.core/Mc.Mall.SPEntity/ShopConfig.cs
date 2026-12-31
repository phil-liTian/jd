using Mc.Mall.Enum;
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
    /// 商户配置实体类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        #region 核销口令
        /// <summary>
        /// 核销口令(不可重复,字母加数字，最多12个)
        /// </summary>
        public string PasswordForVerify { get; set; }

        #endregion

        #region 是否开启评论
        /// <summary>
        /// 是否开启评论
        /// </summary>
        public bool IsComment { get; set; }

        #endregion

        #region 商户分享
        /// <summary>
        /// 微信转发
        /// </summary>
        public Common.WeixinRelay WeixinRelay { get; set; }
        #endregion

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
       /// <summary>
       /// 创建时间
       /// </summary>
        public DateTime CreateTime { get; set; }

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

        /// <summary>
        /// 商户状态
        /// </summary>
        public Status Status { get; set; }

        public ShopConfig()
        {
            Status = Status.Normal;
            IsComment = true;
            UpdateTime = DateTime.Now;
            CreateTime = DateTime.Now;
            WeixinRelay = new Common.WeixinRelay();
        }
    }
}
