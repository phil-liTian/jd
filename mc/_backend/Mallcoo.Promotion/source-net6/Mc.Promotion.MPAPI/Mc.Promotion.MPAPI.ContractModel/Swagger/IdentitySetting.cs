using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Swagger
{
    /// <summary>
    /// 应用基础配置项
    /// </summary>
    public class IdentitySetting
    {
        /// <summary>
        /// 应用标识(建议用域名)
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 跨域策略KEY
        /// </summary>
        public string CorsPolicyKey { get; set; }
    }
}
