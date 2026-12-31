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
    public class GetWinePartListByWaRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 酒局活动ID
        /// </summary>
        public long WaID { get; set; }
    }
}
