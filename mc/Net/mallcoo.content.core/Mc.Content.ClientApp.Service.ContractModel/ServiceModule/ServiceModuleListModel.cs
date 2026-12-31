using Mc.Content.Entity;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    public class ServiceModuleListModel
    {
        public List<ServiceModuleDetailModel> List;
    }

    public class ServiceModuleListResponse : ResponseModel<ServiceModuleListModel>
    {

    }

    public class ServiceModuleListRequest: RequestModel
    {
        public long MallID { get; set; }
    }

    /// <summary>
    /// 根据ID列表查询服务模块入参
    /// </summary>
    public class GetModuleListRequest : RequestModel
    {
        /// <summary>
        /// 服务模块ID列表
        /// </summary>
        public List<long> IdList { get; set; }

        /// <summary>
        /// 状态过滤（0不过滤状态；1查询状态正常的）
        /// </summary>
        public int Search { get; set; } = 1;
    }

    /// <summary>
    /// 查询位置信息入参
    /// </summary>
    public class GetLocationByFacilityRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 楼层ID
        /// </summary>
        public int? FloorID { get; set; }

        /// <summary>
        /// 公共设施标识
        /// </summary>
        public string Facility { get; set; }

        /// <summary>
        /// 位置标题
        /// </summary>
        public string FrontTitle { get; set; }
    }

    public class GetLocationByFacilityResponse : ResponseModel<Mc.Content.Entity.Location>
    {
    }
}
