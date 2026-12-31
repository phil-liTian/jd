using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 获取单个活动 接口入参
    /// </summary>
    public class GetInfoRequest
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 活动id 
        /// </summary>
        public long ActivityId { get; set; }
    }
}
