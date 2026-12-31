using Mallcoo.Lib.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 
    /// </summary>
    public class ChangeStatusRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 产线ID
        /// </summary>
        public long LineID { get; set; }
        /// <summary>
        /// 当前产线状态
        /// </summary>
        public long LineStatus { get; set; }
        /// <summary>
        /// 更改为哪个状态
        /// </summary>
        public long ChangeStatus { get; set; }
    }
}
