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
    /// 添加服务记录
    /// </summary>
    public class AddCMServiceRequest : RequestModel
    {
        /// <summary>
        /// ID   
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 用户ID   
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 商场ID   
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 服务类型   
        /// </summary>
        public ServiceType ServiceType { get; set; }

        /// <summary>
        /// 服务开始时间   
        /// </summary>
        public DateTime? ServiceStartTime { get; set; }

        /// <summary>
        /// 服务结束时间   
        /// </summary>
        public DateTime? ServiceEndTime { get; set; }

        /// <summary>
        /// 服务描述   
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 是否仅保存图片   
        /// </summary>
        public bool OnlyPhoto { get; set; } = false;

        /// <summary>
        /// 图片地址   
        /// </summary>
        public string PhotoList { get; set; }

        /// <summary>
        /// 客户经理ID   
        /// </summary>
        public long ManagerID { get; set; }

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


    }

    public class Response : RequestModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
    }

    public class AddCMServiceResponse : ResponseModel<Response>
    {

    }



}
