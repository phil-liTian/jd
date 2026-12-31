using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity.PageBuild
{
    [BsonIgnoreExtraElements]
    public class PageJson : BaseCommonEntity
    {
        /// <summary>
        /// 配置应用于哪个平台
        /// </summary>
        public PlatForm PlatForm { get; set; }
        /// <summary>
        /// 页面类型：首页、个人中心
        /// </summary>
        public PageType PageType { get; set; }
        public long PageID { get; set; }
        /// <summary>
        /// 可不填
        /// </summary>
        public string AppId { get; set; }
        public string Json { get; set; }
        /// <summary>
        /// 草稿箱ID
        /// </summary>
        public long DraftID { get; set; }
    }
}
