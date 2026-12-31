using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Business
{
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
    }

    /// <summary>
    /// 服务详情
    /// </summary>
    public class MallModuleItem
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
        /// 服务专线
        /// </summary>
        public List<ServiceLineItem> ServiceLineItems { get; set; }
        /// <summary>
        /// 楼层集合
        /// </summary>
        public List<LocationModel> LocationModels { get; set; }
        /// <summary>
        /// 构造
        /// </summary>
        public MallModuleItem()
        {
            LocationModels = new List<LocationModel>();
            ServiceLineItems = new List<ServiceLineItem>();
        }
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
    /// 位置信息
    /// </summary>
    public class LocationModel
    {
        /// <summary>
        /// 楼层ID
        /// </summary>
        public int FloorID { get; set; }
        /// <summary>
        /// 楼层名称
        /// </summary>
        public string FloorName { get; set; }
        /// <summary>
        /// 位置信息集合
        /// </summary>
        public List<LocationModelItem> LocationModelItems { get; set; }
        /// <summary>
        /// 位置数据
        /// </summary>
        public LocationModel()
        {
            LocationModelItems = new List<LocationModelItem>();
        }
    }
    /// <summary>
    /// 位置数据
    /// </summary>
    public class LocationModelItem
    {
        /// <summary>
        /// 街区名称
        /// </summary>
        public string BlockName { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string FrontTitle { get; set; }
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
    }

}
