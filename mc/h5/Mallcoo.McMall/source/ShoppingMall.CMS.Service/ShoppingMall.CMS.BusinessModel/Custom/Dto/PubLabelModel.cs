using Mallcoo.Lib.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    /// <summary>
    /// 公共酒标&徽标Model
    /// </summary>
    public class PubLabelModel
    {
        /// <summary>
        /// 配置Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 属性1
        /// </summary>
        public string Property2 { get; set; }

        /// <summary>
        /// 图片1
        /// </summary>
        public string Photo1 { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }
    }
}
