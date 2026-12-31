using Mc.Content.Entity.CM;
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
    /// 删除服务事项
    /// </summary>
    public class DeleteCMServiceItemRequest : RequestModel
    {
        /// <summary>
        /// 服务事项ID   
        /// </summary>
        public long ID { get; set; }

        
        /// <summary>
        /// 更新人ID   
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新人  
        /// </summary>
        public string Updator { get; set; }



    }


}
