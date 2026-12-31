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
    /// 添加服务事项
    /// </summary>
    public class AddCMServiceItemRequest : RequestModel
    {
        /// <summary>
        /// ID   
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 服务ID   
        /// </summary>
        public long ServiceID { get; set; }

        /// <summary>
        /// 用户ID   
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 服务事项类型枚举   
        /// </summary>
        public ItemType ItemType { get; set; }

        /// <summary>
        /// 客户消费   
        /// </summary>
        public ItemConsume ItemConsume { get; set; }

        /// <summary>
        /// 代客泊车/代客取车   
        /// </summary>
        public ItemPark ItemPark { get; set; }

        /// <summary>
        /// 商场ID   
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 创建人ID   
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人  
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 修改人ID   
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人   
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 备注  
        /// </summary>
        public string Remark { get; set; }


    }


}
