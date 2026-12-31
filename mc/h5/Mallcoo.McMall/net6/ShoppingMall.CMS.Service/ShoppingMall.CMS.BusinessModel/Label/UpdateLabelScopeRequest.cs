using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Label
{
    /// <summary>
    /// 标签适用范围更新接口 入参
    /// </summary>
    public class UpdateLabelScopeRequest
    {
        /// <summary>
        /// 数据ID
        /// </summary>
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
        /// 适用范围
        /// </summary>
        public LabelScope LabelScope { get; set; }
    }
}
