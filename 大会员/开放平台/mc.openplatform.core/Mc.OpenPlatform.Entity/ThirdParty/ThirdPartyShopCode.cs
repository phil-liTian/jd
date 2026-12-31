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
    /// 第三方开发者商户编号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ThirdPartyShopCode : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否为内联(true:内联绑定【开发者ID】，false：外联绑定【第三方系统类型】)
        /// </summary>
        public bool IsInline { get; set; }

        /// <summary>
        /// 开发者ID【DeveloperInfo._id】【内联专用】
        /// </summary>
        public long DevID { get; set; }

        /// <summary>
        /// 第三方系统类型ID【ThirdPartySysType._id】【外联专用】
        /// </summary>
        public string TPSTID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 第三方商户代码
        /// </summary>
        public string ThirdPartyCode { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; }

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

        public  ThirdPartyShopCode(){
            IsDel = false;
            CreateTime = DateTime.Now;
        }

    }

}
