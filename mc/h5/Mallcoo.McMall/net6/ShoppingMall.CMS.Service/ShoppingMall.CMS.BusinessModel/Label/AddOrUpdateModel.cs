using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 新增或者修改标签接口请求 model
    /// </summary>
    public class AddOrUpdateModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 标签名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 关联Photo表
        /// </summary>
        public List<long> Photos { get; set; }

        /// <summary>
        /// 标签说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 标签类型
        /// </summary>
        public LabelType Type { get; set; }

        /// <summary>
        /// 商品服务标签 适用范围
        /// </summary>
        public LabelScope LabelScope { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }

    }
}
