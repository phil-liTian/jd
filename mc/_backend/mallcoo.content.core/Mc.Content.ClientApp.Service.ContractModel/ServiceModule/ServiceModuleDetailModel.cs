using Mc.Content.Entity;
using Mc.Content.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 服务模块模型
    /// </summary>
    public class ServiceModuleDetailModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 标题   
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 标题图标
        /// </summary>
        public string TitleImage { get; set; }
        /// <summary>
        /// 列表描述
        /// </summary>
        public string ListDesc { get; set; }
        /// <summary>
        /// 详情描述
        /// </summary>
        public string DetailDesc { get; set; }
        /// <summary>
        /// 详情图片
        /// </summary>
        public string DetailImage { get; set; }
        /// <summary>
        /// 服务专线列表
        /// </summary>
        public List<ServiceLine> ServiceLineList { get; set; }
        /// <summary>
        /// 位置列表
        /// </summary>
        public List<Location> LocationList { get; set; }
        /// <summary>
        /// 相关服务类型
        /// </summary>
        public RelateServiceType RelatedServiceType { get; set; }
        /// <summary>
        /// 相关服务类型内容
        /// </summary>
        public string RelatedServiceContent { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class ServiceModuleDetailResponse : ResponseModel<ServiceModuleDetailModel>
    {

    }

    public class ServiceModuleDetailRequest : RequestModel
    {
        public long ID { get; set; }
    }
}
