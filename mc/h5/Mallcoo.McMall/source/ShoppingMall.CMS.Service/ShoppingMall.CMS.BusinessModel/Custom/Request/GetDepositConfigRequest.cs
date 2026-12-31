using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取寄存配置入参
    /// </summary>
    public class GetDepositConfigRequest
    {

        public long MallID { get; set; }

        public long ID { get; set; }
    }
}
