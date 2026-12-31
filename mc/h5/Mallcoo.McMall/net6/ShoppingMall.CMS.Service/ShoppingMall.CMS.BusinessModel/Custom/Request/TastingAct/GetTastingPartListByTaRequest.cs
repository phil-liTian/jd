using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取酒局活动对应的参与人列表 接口入参
    /// </summary>
    public class GetTastingPartListByTaRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 品鉴会酒局ID
        /// </summary>
        public long TaID { get; set; }
    }
}
