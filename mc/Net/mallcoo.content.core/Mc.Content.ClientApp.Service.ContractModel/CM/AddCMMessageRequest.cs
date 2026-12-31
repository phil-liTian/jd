using Mc.Content.Enum.Article;
using Mc.Content.Enum.CM;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 添加留言
    /// </summary>
    public class AddCMMessageRequest : RequestModel
    {
        /// <summary>
        /// 用户ID   
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 留言内容   
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 商场ID   
        /// </summary>
        public long MallID { get; set; }


    }


}
