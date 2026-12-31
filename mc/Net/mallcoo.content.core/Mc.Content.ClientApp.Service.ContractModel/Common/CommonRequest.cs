using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 公共服务入参
    /// </summary>
    public class CommonRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; } = 0;
        /// <summary>
        /// 查询类型【0、所有；1、查询已配置位置信息的服务】
        /// </summary>
        public int SearchType { get; set;} = 0;
    }
    /// <summary>
    /// 获取服务详情
    /// </summary>
    public class GetMallModuleItemRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; } = 0;
        /// <summary>
        /// 服务详情
        /// </summary>
        public long ItemID { get; set; } = 0;
        /// <summary>
        /// 街区ID
        /// </summary>
        public string BlockID { get; set; }
        /// <summary>
        /// 楼层ID
        /// </summary>
        public string FloorID { get; set; }
    }
    /// <summary>
    /// 查询服务详情
    /// </summary>
    public class GetMallModuleItemResponse : ResponseModel<GetMallServiceModulesItem> { }

    /// <summary>
    /// 查询服务列表
    /// </summary>
    public class GetMallServiceModulesResponse:ResponseModel<List<GetMallServiceModulesItem>>{ }
    /// <summary>
    /// 服务数据
    /// </summary>
    public class GetMallServiceModulesItem
    {
        /// <summary>
        /// 服务ID
        /// </summary>
        public long ItemID { get; set; }
        /// <summary>
        /// 服务名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }
        /// <summary>
        /// 说明
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 服务专线
        /// </summary>
        public List<ServiceLineItem> ServiceLineItems { get; set; }
        /// <summary>
        /// 是否使用街区
        /// </summary>
        public bool IsUseBlock { get; set; } = false;
        /// <summary>
        /// 是否使用楼层
        /// </summary>
        public bool IsUseFloor { get; set; } = false;
        /// <summary>
        /// 位置列表
        /// </summary>
        public List<LocationItem> LocationItems { get; set; }
        /// <summary>
        /// 街区集合
        /// </summary>
        public List<GetBlockModel> BlockModels { get; set; }
        /// <summary>
        /// 楼层集合
        /// </summary>
        public List<FloorItem> FloorItems { get; set; }
        /// <summary>
        /// 相关服务【0、没有；1、文本；2、图片】
        /// </summary>
        public int RelatedServiceType { get; set; } = 0;
        /// <summary>
        /// 相关服务类型内容
        /// </summary>
        public string RelatedServiceContent { get; set; }

    }
    /// <summary>
    /// 服务专线
    /// </summary>
    public class ServiceLineItem
    {
        /// <summary>
        /// 号码
        /// </summary>
        public string CallNum { get; set; }
    }
    /// <summary>
    /// 位置
    /// </summary>
    public class LocationItem
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string FrontTitle { get; set; }
        /// <summary>
        /// 街区ID
        /// </summary>
        public string BlockID { get; set; }
        /// <summary>
        /// 楼层id
        /// </summary>
        public string FloorID { get; set; }
        /// <summary>
        /// 楼层名称
        /// </summary>
        public string FloorName { get; set; }
        /// <summary>
        /// X
        /// </summary>
        public double InnerLocationX { get; set; }
        /// <summary>
        /// Y
        /// </summary>
        public double InnerLocationY { get; set; }
        /// <summary>
        /// 是否存在坐标信息
        /// </summary>
        public bool IsHasLocationInfo { get; set; } = false;
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 公共设施标识
        /// </summary>
        public string Facility { get; set; }
    }

    /// <summary>
    /// 查询商场街区楼层信息
    /// </summary>
    public class GetBlockFloorModel: ResponseModel
    {
        /// <summary>
        /// 是否有街区
        /// </summary>
        public bool IsHasBlock { get; set; }
        /// <summary>
        /// 街区信息
        /// </summary>
        public List<GetBlockModel> BlockModels { get; set; }
        /// <summary>
        /// 楼层信息【没有街区时】
        /// </summary>
        public List<FloorItem> FloorItems { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public GetBlockFloorModel()
        {
            BlockModels = new List<GetBlockModel>();
            FloorItems = new List<FloorItem>();
        }
    }
    /// <summary>
    /// 街区
    /// </summary>
    public class GetBlockModel
    {
        /// <summary>
        /// 街区ID
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 街区名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 街区下楼层信息数据
        /// </summary>
        public List<FloorItem> FloorItems { get; set; }
        /// <summary>
        /// 构造
        /// </summary>
        public GetBlockModel()
        {
            FloorItems = new List<FloorItem>();
        }
    }
    /// <summary>
    /// 楼层信息
    /// </summary>
    public class FloorItem
    {
        /// <summary>
        /// 楼层ID
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 楼层名称
        /// </summary>
        public string Name { get; set; }
    }
}
