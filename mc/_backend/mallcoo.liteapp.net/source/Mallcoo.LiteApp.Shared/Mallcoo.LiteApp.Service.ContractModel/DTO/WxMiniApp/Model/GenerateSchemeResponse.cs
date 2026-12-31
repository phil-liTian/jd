using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel
{
    /// <summary>
    /// 微信Schema功能
    /// </summary>
    public class GenerateSchemeResponse
    {
        /// <summary>
        /// 微信提供的Schema的Url
        /// </summary>
        public string SchemaUrl { get; set; }

        /// <summary>
        /// 猫酷的Url，如果使用在短信中，注意一定要使用这个功能
        /// </summary>
        public string LiteAppUrl { get; set; }

    }
}
