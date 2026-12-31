using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Entity
{
    /// <summary>
    /// 接口权限表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Authority : IAutoIncr<long>
    {
        #region 常量

        /// <summary>
        /// 权限ID
        /// </summary>
        public const string AuthID = "AuthID";

        #endregion

        /// <summary>
        /// 接口权限ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 权限分类ID
        /// </summary>
        [BsonElement(AuthorityClassify.ACID)]
        public long AuthorityClassifyID { get; set; }

        /// <summary>
        /// 权限名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 接口名称(例：/coupon/getCoupon)
        /// </summary>
        public string APIName { get; set; }

        /// <summary>
        /// 接口描述
        /// </summary>
        public string APIDesc { get; set; }

        /// <summary>
        /// 是否重定向（到接口配置）
        /// </summary>
        public bool IsRedirect { get; set; }


        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 最后修改人名称
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }


        /// <summary>
        /// 构造
        /// </summary>
        public Authority()
        {
            CreateTime = DateTime.Now;
        }

    }
}
