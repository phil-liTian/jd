using System;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.OpenPlatformExt
{
    [BsonIgnoreExtraElements]
    public class ThirdPartyShopCode:IEntity<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 是否内联（开发者内联）（第三方外联）
        /// </summary>
        public bool IsInline { get; set; }
        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevID { get; set; }
        /// <summary>
        /// 第三方ID （如：pinganfu）
        /// </summary>
        public string TPSTID { get; set; }
        /// <summary>
        /// 门店ID（猫酷）
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 第三方门店ID
        /// </summary>
        public string ThirdPartyCode { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public  bool IsDel { get; set; }

        public long CreateID { get; set; }
        public string CreateName { get; set; }
        public DateTime CreateTime { get; set; }
        public long UpdateID { get; set; }
        public string UpdateName { get; set; }
        public DateTime UpdateTime { get; set; }
    }
}
