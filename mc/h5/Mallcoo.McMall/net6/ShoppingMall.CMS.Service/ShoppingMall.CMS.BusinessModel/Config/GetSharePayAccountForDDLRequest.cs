using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    /// <summary>
    /// 获取抽佣账户列表数据 接口入参
    /// </summary>
    public class GetSharePayAccountForDDLRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public long GroupID { get; set; }
    }
}
