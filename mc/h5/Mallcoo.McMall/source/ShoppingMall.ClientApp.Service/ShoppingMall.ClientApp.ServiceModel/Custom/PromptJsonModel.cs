using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom
{
    /// <summary>
    /// 酉无忌Prompt
    /// </summary>
    public class PromptJsonModel
    {
        /// <summary>
        /// 标识ID
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// prompt 内容
        /// </summary>
        public string prompt { get; set; }
    }
}
