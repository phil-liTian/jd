using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{

    /// <summary>
    /// mp后台页面管理配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SysfunctionConfig : BaseEntity
    {
        /// <summary>
        /// function 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// function Code
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 子集
        /// </summary>
        public List<SysFunctionNode> Nodes { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public long Sort { get; set; }

        public SysfunctionConfig()
        {
            Nodes=new List<SysFunctionNode>();
        }
    }
    /// <summary>
    /// 子类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SysFunctionNode
    {
        /// <summary>
        /// 站点Id
        /// </summary>
        public long SiteId { get; set; }
        /// <summary>
        /// function 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// function Code
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 跳转地址
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public long Sort { get; set; }


    }

}
