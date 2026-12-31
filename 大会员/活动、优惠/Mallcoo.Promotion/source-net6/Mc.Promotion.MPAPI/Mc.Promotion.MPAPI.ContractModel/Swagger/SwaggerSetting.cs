using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Swagger
{
    /// <summary>
    /// Swagger 配置选项
    /// </summary>
    public class SwaggerSetting
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; } = "MyTest";

        /// <summary>
        /// 版本号
        /// </summary>
        public string Version { get; set; } = "v1";

        /// <summary>
        /// 应用联系人
        /// </summary>
        public string ContactName { get; set; }

        /// <summary>
        /// 联系EMAIL
        /// </summary>
        public string ContactEmail { get; set; }

        /// <summary>
        /// 网址
        /// </summary>
        public string ContactUrl { get; set; }

        /// <summary>
        /// 是否启用验证
        /// </summary>
        public bool IsAuth { get; set; }

        public string Proxy { get; set; }
    }
}
