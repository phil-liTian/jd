using Mc.Content.Entity;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Content.MP.WebSite.Models
{
    public class ServiceModuleModel
    {
        public ServiceModule ServiceModuleVM { get; set; }

        public Mc.Mall.GeneralEntity.Mall MallVM { get; set; }

        public List<Entity.Photo> PhotoListVM { get; set; }

        public bool IsAdmin { get; set; }
        /// <summary>
        /// 是否使用街区
        /// </summary>
        public bool IsUseBlockMap { get; set; } = false;
        /// <summary>
        /// 是否高阶版地图
        /// </summary>
        public bool IsAdvancedMap { get; set; } = false;
        /// <summary>
        /// 街区
        /// </summary>
        public List<MallBlockItem> BlockItems { get; set; }
        /// <summary>
        /// 楼层
        /// </summary>
        public List<MallFloorItem> FloorItems { get; set; }
        /// <summary>
        /// 商户列表
        /// </summary>
        public List<ShopItem> ShopItems { get; set; }
        /// <summary>
        /// 公共配置
        /// </summary>
        public List<MallMapFacilityItem> MallMapFacilityItems { get; set; }

        public ServiceModuleModel()
        {
            ServiceModuleVM = new ServiceModule();
            MallVM = new Mall.GeneralEntity.Mall();
            PhotoListVM = new List<Entity.Photo>();
            IsUseBlockMap = false;
            IsAdvancedMap = false;
            BlockItems = new List<MallBlockItem>();
            FloorItems = new List<MallFloorItem>();
            ShopItems = new List<ShopItem>();
            MallMapFacilityItems = new List<MallMapFacilityItem>();
        }
    }

    public class MallMapFacilityItem
    {
        /// <summary>
        /// key
        /// </summary>
        public string ItemKey { get; set; }
        /// <summary>
        /// value
        /// </summary>
        public string ItemValue { get; set; }
        /// <summary>
        /// 构造
        /// </summary>
        public MallMapFacilityItem() { }
        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="itemKey"></param>
        /// <param name="itemValue"></param>
        public MallMapFacilityItem(string itemKey, string itemValue)
        {
            ItemKey = itemKey;
            ItemValue = itemValue;
        }
    }

    public class ServiceModuleListModel
    {
        public List<ServiceModule> ServiceModuleListTemplateVM { get; set; }

        public List<ServiceModule> ServiceModuleListVM { get; set; }
        public bool IsAdmin { get; set; }

    }
    /// <summary>
    /// 街区
    /// </summary>
    public class MallBlockItem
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
        /// 街区下楼层
        /// </summary>
        public List<MallFloorItem> BlockFloorItems { get; set; }

        public MallBlockItem()
        {
            BlockFloorItems = new List<MallFloorItem>();
        }
    }
    /// <summary>
    /// 楼层
    /// </summary>
    public class MallFloorItem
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

    /// <summary>
    /// 商户
    /// </summary>
    public class ShopItem
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 是否有坐标
        /// </summary>
        public bool IsHasCoordinate { get; set; }
    }
}