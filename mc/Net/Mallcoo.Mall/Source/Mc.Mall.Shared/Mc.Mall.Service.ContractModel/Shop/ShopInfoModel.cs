using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 获取商户列表数据请求
    /// </summary>
    public class GetShopListRequest : RequestModel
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
        /// 按关键字搜索
        /// </summary>
        public string Keyword { get; set; }
        /// <summary>
        /// true时获取商户优惠信息，false时不获取。获取有一定性能损耗，建议不需要时不获取
        /// </summary>
        public bool IsGetPromtion { get; set; }
        /// <summary>
        /// true只返回有优惠的商户，false只返回没有优惠的商户，可选条件，不填为全部商户
        /// </summary>
        public bool? HasPromotion { get; set; }
        /// <summary>
        /// 获取商户个数
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 商户类型
        /// </summary>
        public ShopType? ShopType { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        public int? BlockID { get; set; }
    }

    /// <summary>
    /// 获取商户列表数据请求
    /// </summary>
    public class GetShopPageListRequest : RequestModel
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
        /// 街区ID
        /// </summary>
        public int? BlockID { get; set; }

        /// <summary>
        /// 一级业态ID
        /// </summary>
        public int? CommercialTypeID { get; set; }

        /// <summary>
        /// 按关键字搜索
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int PageIndex = 1;

        /// <summary>
        /// 页大小
        /// </summary>
        public int PageSize = 10;

    }


    public class GetShopListResponse : ResponseModel<List<ShopInfoModel>>
    {

    }






    /// <summary>
    /// 获取商户数据请求
    /// </summary>
    public class GetShopInfoRequest : RequestModel, Raven.Rpc.IContractModel.ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商家编号
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 商家主数据ID
        /// </summary>
        public string MainID { get; set; }
        /// <summary>
        /// 是否忽略状态
        /// </summary>
        public bool IsIgoredStatus { get; set; }
        /// <summary>
        /// 组装seachkey
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return string.Format("mallId:{0},shopId:{1}", MallID, ShopID);
        }
    }

    /// <summary>
    /// 商户id是否存在
    /// </summary>
    public class ExistsShopIDsRequest : RequestModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public List<long> ShopIDs { get; set; }
    }

    /// <summary>
    /// 更新商户数据请求
    /// </summary>
    public class UpdateShopInfoRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        public List<ShopFloor> ShopFloorList { get; set; }
    }


    public class GetShopInfoResponse : ResponseModel<ShopInfoModel>
    {

    }

    /// <summary>
    /// 更新商户状态请求
    /// </summary>
    public class UpdateShopStatusRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public ShopStatus Status { get; set; }
    }


    public class ShopInfoModel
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
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// ShopCode(Crm)
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 补充名称(门店名称)(别名)
        /// </summary>
        public string SecondaryName { get; set; }
        /// <summary>
        ///拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        /// 商户类型：1普通,2餐饮,3影院,4KTV,5冰场
        /// </summary>
        public int ShopType { get; set; }
        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        ///商户、品牌宣传图片(头图)
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 标签
        /// </summary>
        public List<string> TagList { get; set; }
        /// <summary>
        /// 业态ID 一级
        /// </summary>
        public int CommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 一级
        /// </summary>
        public string CommercialTypeName { get; set; }
        /// <summary>
        /// 业态ID 二级
        /// </summary>
        public int SubCommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 二级
        /// </summary>
        public string SubCommercialTypeName { get; set; }
        /// <summary>
        /// 业态颜色值
        /// </summary>
        public string CategoryColor { get; set; }
        /// <summary>
        /// 街区ID
        /// </summary>
        public int BlockID { get; set; }

        /// <summary>
        /// 街区名称
        /// </summary>
        public string BlockName { get; set; }
        /// <summary>
        /// 楼层系统id
        /// </summary>
        public int FloorID;

        /// <summary>
        ///所在楼层
        /// </summary>
        public string FloorName;

        /// <summary>
        /// 商铺和楼层多对多关系列表
        /// </summary>
        public List<ShopFloor> ShopFloorList { get; set; }

        /// <summary>
        /// 是否有优惠
        /// </summary>
        public bool HasPromotion { get; set; }

        /// <summary>
        /// 是否有活动
        /// </summary>
        public bool HasActivity { get; set; }

        /// <summary>
        /// 是否有团购
        /// </summary>
        public bool HasGroupon { get; set; }

        /// <summary>
        /// 优惠名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 营业状态：营业中|1，停止营业|2，装修中|3,即将开业|4
        /// </summary>
        public ShopOperatingStatus OpStatus { get; set; }

        /// <summary>
        /// 营业时间
        /// </summary>
        public string BusinessHours { get; set; }

        /// <summary>
        /// 营业面积
        /// </summary>
        public double Area { get; set; }

        /// <summary>
        /// 商户状态
        /// </summary>
        public ShopStatus Status { get; set; }


        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }

        /// <summary>
        /// 人均
        /// </summary>
        public double PerCost { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        ///商户电话列表
        /// </summary>
        public List<TelPhone> TelphoneList { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        #region 商户返回优惠时间与优惠内容

        /// <summary>
        /// 卡优惠结束时间
        /// </summary>
        public DateTime? PromotionEndTime { get; set; }

        /// <summary>
        /// 卡优惠内容
        /// </summary>
        public string PromotionInfo { get; set; }

        #endregion

        /// <summary>
        /// 商户模式
        /// </summary>
        public ShopMode ShopMode { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 是否积分商户
        /// </summary>
        public bool IsBonusShop { get; set; }

        /// <summary>
        /// 主数据系统商家id
        /// </summary>
        public string MainID { get; set; }

        /// <summary>
        /// 角标
        /// </summary>
        public string Corner { get; set; }

    }
    public class TelPhone
    {
        /// <summary>
        /// 号码说明
        /// </summary>
        public string PhoneRemark { get; set; }
        /// <summary>
        /// 固定电话号码
        /// </summary>
        public string Phone { get; set; }
    }

    public class UpdateShopDoorLocRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 室内定位坐标X
        /// </summary>
        public double InnerLocationX;

        /// <summary>
        /// 室内定位坐标Y
        /// </summary>
        public double InnerLocationY;

        /// <summary>
        /// 平面图中区域ID
        /// </summary>
        public string MapAreaID;
    }

    public class UpdateShopListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户列表
        /// </summary>
        public List<UpdateShopModel> UpdateShopModelList { get; set; }
    }
    public class UpdateShopModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public string ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 补充名称(门店名称)(别名)
        /// </summary>
        public string SecondaryName { get; set; }

        /// <summary>
        /// 快速查询号
        /// </summary>
        public string SearchNum { get; set; }

        /// <summary>
        ///拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        /// 商家编号
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 业态ID 一级
        /// </summary>
        public string CommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 一级
        /// </summary>
        public string CommercialTypeName { get; set; }
        /// <summary>
        /// 业态ID 二级
        /// </summary>
        public string SubCommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 二级
        /// </summary>
        public string SubCommercialTypeName { get; set; }
        /// <summary>
        /// 商户类型
        /// </summary>
        public ShopType ShopType { get; set; }
        /// <summary>
        /// 商户模式
        /// </summary>
        public ShopMode ShopMode { get; set; }
        /// <summary>
        /// 商户状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 商户地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        ///商户电话列表
        /// </summary>
        public List<TelPhone> TelphoneList { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
    }

    /// <summary>
    /// 营业状态
    /// </summary>
    public enum ShopOperatingStatus
    {
        /// <summary>
        /// 营业中|1
        /// </summary>
        Open = 1,

        /// <summary>
        /// 停止营业|2
        /// </summary>
        Close = 2,

        /// <summary>
        /// 装修中|3
        /// </summary>
        Decorating = 3,

        /// <summary>
        /// 即将开业|4
        /// </summary>
        OpenSoon = 4
    }

    /// <summary>
    /// 商户状态
    /// </summary>
    public enum ShopStatus
    {
        /// <summary>
        /// 删除|-1
        /// </summary>
        Deleted = -1,

        /// <summary>
        /// 冻结|0
        /// </summary>
        Freezed = 0,

        /// <summary>
        /// 正常|1
        /// </summary>
        Normal = 1
    }

    #region 增加商铺楼层多对多关系
    /// <summary>
    ///商户楼层
    /// </summary>
    public class ShopFloor
    {
        /// <summary>
        /// 楼层系统id
        /// </summary>
        public int FloorID;

        /// <summary>
        ///所在楼层
        /// </summary>
        public string FloorName;

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo;

        /// <summary>
        /// 室内定位坐标X
        /// </summary>
        public double InnerLocationX;

        /// <summary>
        /// 室内定位坐标Y
        /// </summary>
        public double InnerLocationY;

        /// <summary>
        /// 平面图中区域ID
        /// </summary>
        public string MapAreaID;

        /// <summary>
        /// 是否删除
        /// </summary>
        public Boolean DelLoc;

        /// <summary>
        /// 初始化默认值
        /// </summary>
        public ShopFloor()
        {
            InnerLocationX = 0;
            InnerLocationY = 0;
            DelLoc = false;
        }

    }
    #endregion

    public class ShopCountModel
    {
        public long Count { get; set; }
    }

    public class GetShopCountRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetShopCountResponse : ResponseModel<ShopCountModel>
    {

    }

    public class UpdateShopInfoModel
    {
        /// <summary>
        /// 补充名称(门店名称)(别名)
        /// </summary>
        public string SecondaryName { get; set; }
        /// <summary>
        ///拼音
        /// </summary>
        public string PinYin { get; set; }
        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        ///商户、品牌宣传图片(头图)
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 人均
        /// </summary>
        public double PerCost { get; set; }
        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        ///商户电话列表
        /// </summary>
        public List<TelPhone> TelphoneList { get; set; }
    }

    public class UpdateShopInfoDataRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 补充名称(门店名称)(别名)
        /// </summary>
        public string SecondaryName { get; set; }
        /// <summary>
        ///拼音
        /// </summary>
        public string PinYin { get; set; }
        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        ///商户、品牌宣传图片(头图)
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 人均
        /// </summary>
        public double PerCost { get; set; }
        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        ///商户电话列表
        /// </summary>
        public List<TelPhone> TelphoneList { get; set; }
    }
}
