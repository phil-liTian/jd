using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.DianZiYan
{
    /// <summary>
    /// 电子烟 商户客服发消息记录
    /// 
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ECShopSendNewsLog: LIDEntity
    {
        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户标签集合
        /// </summary>
        public string UserTags { get; set; }

        /// <summary>
        /// 买单交易标签首个店铺
        /// </summary>
        public string TagShop { get; set; }

        /// <summary>
        /// 商户微信客服图片 MediaID 
        /// </summary>
        public string MediaID { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 错误Code
        /// </summary>
        public long ErrorCode { get; set; }

        /// <summary>
        /// 错误提示
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 错误方法
        /// </summary>
        public string ErrorMethod { get; set; }


    }


}
