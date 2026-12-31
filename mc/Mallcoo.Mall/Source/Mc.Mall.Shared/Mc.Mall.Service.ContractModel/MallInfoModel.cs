using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 商场信息更新项
    /// </summary>
    public enum MallUpdateItem
    {
        /// <summary>
        /// 未选择
        /// </summary>
        NONE = -1,
        /// <summary>
        /// 楼层
        /// </summary>
        Floor = 0,
        /// <summary>
        /// 商户-落位
        /// </summary>
        Location = 1,
        /// <summary>
        /// 商户-商铺主入口
        /// </summary>
        Entrance = 2,
        /// <summary>
        /// 商户-铺位
        /// </summary>
        FloorMapArea = 3,
        /// <summary>
        /// 中心点
        /// </summary>
        CenterPoint = 4
    }

    /// <summary>
    /// 获取商场数据请求
    /// </summary>
    public class GetMallInfoRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetMallInfoListRequest : RequestModel
    {

        /// <summary>
        /// 集团ID
        /// </summary>
        public long? GroupID { get; set; }

        /// <summary>
        /// 主数据系统ID
        /// </summary>
        public string MainID { get; set; }

        /// <summary>
        /// 私有化CRM系统项目ID
        /// </summary>
        public long? PrivateCRMMallID { get; set; }
    }

    /// <summary>
    /// 获取所有商场列表
    /// </summary>
    public class GetAllMallListRequest : RequestModel
    {
        /// <summary>
        /// 获取范围：默认获取所有正常的商场，传1获取所有正常和冻结的商场，传2获取所有商场
        /// </summary>
        public int GetMallType { get; set; }
    }

    /// <summary>
    /// 获取商场列表请求
    /// </summary>
    public class GetMallListRequest : RequestModel
    {
        public List<long> MallIDList { get; set; }
        /// <summary>
        ///所在城市
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 删除|-1,冻结|0,正常|1
        /// </summary>
        public int? Status { get; set; }
        /// <summary>
        /// 关键字
        /// </summary>
        public string Keywords { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 每页行数
        /// </summary>
        public int PageSize { get; set; }
    }
    /// <summary>
    /// 获取集团下商场
    /// </summary>
    public class GetGroupMallRequest
    {
        /// <summary>
        /// 根据商场ID，查询所有同集团商场
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 根据集团ID，查询所有同集团商场
        /// </summary>
        public long GroupID { get; set; }
    }

    public class GetGroupMallResponse : ResponseModel<MallInfoSimpleModelList>
    { }


    /// <summary>
    /// 更新商场数据请求
    /// </summary>
    public class UpdateMallInfoRequest : RequestModel
    {
        public MallUpdateItem UpdateItem { get; set; }
        public MallInfoModel MallInfo { get; set; }
    }
    public class GetAllMallListResponse : ResponseModel<List<AllMallListModel>>
    {

    }

    public class GetMallInfoResponse : ResponseModel<MallInfoModel>
    {

    }
    public class GetMallListResponse : ResponseModel<List<MallInfoModel>>
    {

    }

    public class GetMallInfoListResponse : ResponseModel<List<MallModel>>
    {

    }

    public class GetMallListExtResponse : ResponseModel<GetMallListModel>
    {

    }
    public class GetMallListModel
    {
        public List<MallInfoModel> List { get; set; }

        public long Count { get; set; }
    }

    public class AllMallListModel
    {
        /// <summary>
        ///ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///商场状态
        /// </summary>
        public Status Status { get; set; }

    }
    public class MallInfoModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 主数据系统项目id
        /// </summary>
        public string MainID { get; set; }
        /// <summary>
        /// 商场Logo
        /// </summary>
        public string MallLogo { get; set; }
        /// <summary>
        ///街区
        /// </summary>
        public List<Block> BlockList { get; set; }
        /// <summary>
        ///楼层
        /// </summary>
        public List<Floor> FloorList { get; set; }
        /// <summary>
        ///地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 所在省份
        /// </summary>
        public string Province { get; set; }
        /// <summary>
        /// 所在省份ID
        /// </summary>
        public long ProvinceID { get; set; }
        /// <summary>
        ///所在城市
        /// </summary>
        public string City { get; set; }
        /// <summary>
        ///所在城市ID
        /// </summary>
        public long CityID { get; set; }
        /// <summary>
        /// 所在区县
        /// </summary>
        public string District { get; set; }
        /// <summary>
        /// 所在区县ID
        /// </summary>
        public long DistrictID { get; set; }
        /// <summary>
        ///联系电话
        /// </summary>
        public string Telphone { get; set; }
        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }
        #region 地图
        /// <summary>
        /// 是否有路径规划
        /// </summary>
        public bool IsHaveMapRoute { get; set; }

        /// <summary>
        /// 是否支持室内定位（web）
        /// </summary>
        public bool IsSupWebNavi { get; set; }
        #endregion
        /// <summary>
        /// 地图坐标
        /// </summary>
        public Loc Location { get; set; }
        #region 开关模块
        /// <summary>
        /// 是否支持地图模块
        /// </summary>
        public bool IsSupMap { get; set; }
        /// <summary>
        /// 地图版本名称
        /// </summary>
        public string MapVersion { get; set; }
        /// <summary>
        /// 是否支持导航模块
        /// </summary>
        public bool IsSupNavi { get; set; }
        /// <summary>
        /// 导航版本名称
        /// </summary>
        public string NaviVersion { get; set; }
        /// <summary>
        /// 是否支持定位模块
        /// </summary>
        public bool IsSupLocation { get; set; }
        /// <summary>
        /// 定位版本名称
        /// </summary>
        public string LocationVersion { get; set; }
        #endregion

        /// <summary>
        /// 是否集团商场
        /// </summary>
        public bool IsGroup { get; set; }

        /// <summary>
        /// 删除|-1,冻结|0,正常|1
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long? GroupID { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
    }
    public class MallInfoSimpleModelList
    {
        public List<MallInfoSimpleModel> List { get; set; }

        public long Count { get; set; }
    }
    public class MallInfoSimpleModel
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 集团Name
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long SubGroupID { get; set; }
        /// <summary>
        /// 子集团Name
        /// </summary>
        public string SubGroupName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///所在城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所在城市ID
        /// </summary>
        public long CityID { get; set; }

        /// <summary>
        /// 地图坐标
        /// </summary>
        public Loc Location { get; set; }

        ///// <summary>
        ///// 省
        ///// </summary>
        ////public long ProvinceID { get; set; }

        ///// <summary>
        ///// 省
        ///// </summary>
        ////public string Province { get; set; }

        ///// <summary>
        ///// 区
        ///// </summary>
        ////public long DistrictID { get; set; }

        ///// <summary>
        ///// 区
        ///// </summary>
        ////public string District { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }
    }

    /// <summary>
    /// 街区
    /// </summary>
    public class Block
    {
        /// <summary>
        ///街区编号
        /// </summary>
        public int ID;

        /// <summary>
        /// 街区名称
        /// </summary>
        public string Name;

        /// <summary>
        /// 街区名称
        /// </summary>
        public string Description;

        /// <summary>
        /// 街区中心点
        /// </summary>
        public InnerLoc CenterLoc;

        /// <summary>
        /// 楼层列表
        /// </summary>
        public List<Floor> FloorList;
    }
    /// <summary>
    /// 室内定位坐标
    /// </summary>
    public class InnerLoc
    {
        /// <summary>
        /// x轴
        /// </summary>
        public double X;
        /// <summary>
        /// y轴
        /// </summary>
        public double Y;

        /// <summary>
        /// 
        /// </summary>
        public InnerLoc() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public InnerLoc(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

    /// <summary>
    ///楼层
    /// </summary>
    public class Floor
    {
        /// <summary>
        /// 楼层编号
        /// </summary>
        public int ID;

        /// <summary>
        ///楼层
        /// </summary>
        public string Name;

        /// <summary>
        ///楼层业态，多个以/分隔
        /// </summary>
        public string Tag;

        /// <summary>
        /// 是否有停车场
        /// </summary>
        public bool IsHavePark;

        /// <summary>
        /// 是否有商户
        /// </summary>
        public bool IsHaveShop;

        /// <summary>
        /// 是否是入口楼层
        /// </summary>
        public bool IsEntrance;

        /// <summary>
        /// 构造函数
        /// </summary>
        public Floor()
        {
            IsHavePark = false;
            IsHaveShop = true;
            IsEntrance = false;
        }
    }



    public class GetMPConfigInfoRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetMPConfigInfoResponse : ResponseModel<MPConfigInfoModel>
    {

    }

    public class MPConfigInfoModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 微信开发接口AppID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 微信开发接口AppSecret
        /// </summary>
        public string AppSecret { get; set; }

    }


    public class GetProjectConfigIDRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }


    public class GetProjectConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
    public class GetProjectConfigModel
    {
        public long ProjectConfigID { get; set; }

        /// <summary>
        /// 商场ID列表
        /// </summary>
        public List<long> MallIDList { get; set; }

        /// <summary>
        /// 是否集团商场
        /// </summary>
        public bool IsGroup { get; set; }
    }

    /// <summary>
    /// 地理位置类
    /// </summary>
    public class Loc
    {
        /// <summary>
        ///经度
        /// </summary>
        public double longitude;

        /// <summary>
        ///纬度
        /// </summary>
        public double latitude;

    }

    /// <summary>
    /// 集团商场
    /// </summary>
    public class GroupMallModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

    }
    /// <summary>
    /// 集团集合
    /// </summary>
    public class GroupModel
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 集团Name
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// 集团商场集合
        /// </summary>
        public List<GroupMallModel> GroupMallList { get; set; }
    }
    /// <summary>
    /// 所有集团及集团商场
    /// </summary>
    public class AllGroupMallModel
    {
        /// <summary>
        /// 集团集合
        /// </summary>
        public List<GroupModel> GroupList { get; set; }
    }

    public class AllGroupMallRequest
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public class MallModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long? GroupID { get; set; }

        /// <summary>
        /// 私有化CRM商场id
        /// </summary>
        public long PrivateCRMMallID { get; set; }

        /// <summary>
        /// 商场状态
        /// </summary>
        public Status Status { get; set; }

    }


}
