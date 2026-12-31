using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 获取PromotionDisplayStyleResponse真实数据
    /// </summary>
    public class GetActDisplayStyleRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public PromotionUsedForType Type { get; set; } = PromotionUsedForType.Activity;
        /// <summary>
        /// 自定义分类ID(一级)
        /// </summary>
        public long? CategoryID { get; set; }

        /// <summary>
        /// 自定义分类ID(二级)
        /// </summary>
        public long? SubCategoryID { get; set; }

    }
}
