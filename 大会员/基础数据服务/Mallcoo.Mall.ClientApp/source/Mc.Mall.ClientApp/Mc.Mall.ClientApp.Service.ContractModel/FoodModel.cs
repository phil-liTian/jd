using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 商户
    /// </summary>
    public class FoodListModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 业态ID 二级
        /// </summary>
        public int SubCommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 二级
        /// </summary>
        public string SubCommercialTypeName { get; set; }

        /// <summary>
        /// 街区名称
        /// </summary>
        public string BlockName { get; set; }

        /// <summary>
        ///所在楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        ///所在楼层（多楼层时的展现）
        /// </summary>
        public string FloorNameExt { get; set; }

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }

        /// <summary>
        /// 铺位号（多商铺时的展现）
        /// </summary>
        public string DoorNoExt { get; set; }

        /// <summary>
        /// 根据街区、楼层、铺位号拼接的地址
        /// </summary>
        public string AddressExt { get; set; }

        /// <summary>
        /// 角标
        /// </summary>
        public string Corner { get; set; }

        /// <summary>
        /// 角标底色
        /// </summary>
        public string ConerColor { get; set; }

        /// <summary>
        /// 点赞总数
        /// </summary>
        public int PraiseSum { get; set; }

        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 是否有优惠
        /// </summary>
        public bool HasPromotion { get; set; }

        /// <summary>
        /// 是否有团购
        /// </summary>
        public bool HasGroupon { get; set; }

        /// <summary>
        /// 人均消费
        /// </summary>
        public double PerCost { get; set; }

        /// <summary>
        /// 卡优惠结束时间
        /// </summary>
        public DateTime? PromotionEndTime { get; set; }
        /// <summary>
        /// 卡优惠内容
        /// </summary>
        public string PromotionInfo { get; set; }
        /// <summary>
        /// 营业状态
        /// </summary>
        public string OpStatus { get; set; }
    }

    /// <summary>
    /// 美食排序
    /// </summary>
    public class FoodOrderModel: Shop
    {
        /// <summary>
        /// 是否有订座
        /// </summary>
        public bool HasReservation { get; set; }
        /// <summary>
        /// 是否有排号
        /// </summary>
        public bool HasLineUp { get; set; }
    }
    /// <summary>
    /// 商户
    /// </summary>
    public class FoodModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        /// 业态ID 一级
        /// </summary>
        public int CommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 一级
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 业态名称 二级
        /// </summary>
        public string SubCommercialTypeName { get; set; }

        /// <summary>
        /// 商户模式
        /// </summary>
        public ShopMode ShopMode { get; set; }

        /// <summary>
        /// 街区名称
        /// </summary>
        public string BlockName { get; set; }

        /// <summary>
        /// 楼层ID
        /// </summary>
        public int? FloorID;

        /// <summary>
        ///所在楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        ///所在楼层（多楼层时的展现）
        /// </summary>
        public string FloorNameExt { get; set; }

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }

        /// <summary>
        /// 铺位号（多商铺时的展现）
        /// </summary>
        public string DoorNoExt { get; set; }

        /// <summary>
        /// 根据街区、楼层、铺位号拼接的地址
        /// </summary>
        public string AddressExt { get; set; }

        /// <summary>
        /// 商铺和楼层多对多关系列表
        /// </summary>
        public List<ShopFloor> ShopFloorList;

        /// <summary>
        /// 角标
        /// </summary>
        public string Corner { get; set; }
        /// <summary>
        /// 角标底色
        /// </summary>
        public string ConerColor { get; set; }

        /// <summary>
        /// 点赞总数
        /// </summary>
        public int PraiseSum { get; set; }

        /// <summary>
        /// 评论总数
        /// </summary>
        public long CommentCount { get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        public string Tag { get; set; }

        /// <summary>
        /// 商户、品牌宣传图片(头图)
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        ///商户电话
        /// </summary>
        public string Telphone { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 是否有优惠
        /// </summary>
        public bool HasPromotion { get; set; }

        /// <summary>
        /// 是否有团购
        /// </summary>
        public bool HasGroupon { get; set; }

        /// <summary>
        /// 关联（优惠活动团购等）
        /// </summary>
        public List<ProData> ProList { get; set; }

        /// <summary>
        /// 是否开启评论
        /// </summary>
        public bool IsComment { get; set; }
    }

    #region 获取列表
    /// <summary>
    /// 商户列表参数
    /// </summary>
    public class GetFoodListRequest : RequestModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 关键字搜索
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// 菜系
        /// </summary>
        public long SubCategoryID { get; set; }

        public List<long> CuisineList { get; set; }

        /// <summary>
        /// 排序字段,1:默认排序; 2：点赞最多; 3：优惠优先; 4：团购优先; 5：名称A-Z; 6：名称Z-A
        /// </summary>
        public int OrderField { get; set; }

        public int PageIndex = 1;

        public int PageSize = 10;
    }

    public class GetFoodListModel
    {
        /// <summary>
        /// 是否有地图
        /// </summary>
        public bool HasMap { get; set; }

        /// <summary>
        /// 是否有餐饮
        /// </summary>
        public bool HasFood { get; set; }

        public List<FoodListModel> FoodList { get; set; }

        public GetFoodListModel()
        {
            HasMap = false;
            FoodList = new List<FoodListModel>();
        }
    }

    /// <summary>
    /// 商户列表结果
    /// </summary>
    public class GetFoodListResponse : ResponseModel<GetFoodListModel>
    {
    }
    #endregion


    #region 获取详情
    /// <summary>
    /// 商户详情参数
    /// </summary>
    public class GetFoodRequest : RequestModel
    {
        public long ID { get; set; }

        public long MallID { get; set; }
    }

    /// <summary>
    /// 商户详情结果
    /// </summary>
    public class GetFoodResponse : ResponseModel<ShopModel>
    {

    }
    #endregion
}
