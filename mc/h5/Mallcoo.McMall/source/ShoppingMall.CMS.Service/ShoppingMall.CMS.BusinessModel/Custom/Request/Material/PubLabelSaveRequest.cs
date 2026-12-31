using Mallcoo.Lib.Enum;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 保存公共酒标/徽标接口入参
    /// </summary>
    public class PubLabelSaveRequest
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 定制类型 3|徽标 4|酒标
        /// </summary>
        public CustomConfigType Type { get; set; }

        /// <summary>
        /// 背景名称，对应CustomConfig中的Property2
        /// </summary>
        public string Property2 { get; set; }

        /// <summary>
        /// 背景图，对应CustomConfig中的Photo1
        /// </summary>
        public string Photo1 { get; set; }

        public PubLabelSaveRequest()
        {
            
        }

    }
}
