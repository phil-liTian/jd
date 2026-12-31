using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Mc.Mall.Entity.MallQA;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 商户
    /// </summary>
    public class ShopListModel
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
        /// 业态ID 一级
        /// </summary>
        public int CommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 二级
        /// </summary>
        public string SubCommercialTypeName { get; set; }

        /// <summary>
        /// 街区名称
        /// </summary>
        public string BlockName { get; set; }

        /// <summary>
        /// 楼层ID
        /// </summary>
        public long FloorID;

        /// <summary>
        ///所在楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }

        /// <summary>
        /// 商铺和楼层多对多关系列表
        /// </summary>
        public List<ShopFloor> ShopFloorList;

        /// <summary>
        /// 角标
        /// </summary>
        public string Corner { get; set; }

        /// <summary>
        /// 点赞总数
        /// </summary>
        public int PraiseSum { get; set; }

        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        ///商户电话
        /// </summary>
        public string Telphone { get; set; }
    }

    /// <summary>
    /// 商户
    /// </summary>
    public class ShopModel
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
        /// 商户类型
        /// </summary>
        public ShopType ShopType { get; set; }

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
        /// 商户地址
        /// </summary>
        public string Address { get; set; }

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
        ///商户电话（建议弃用，改用TelphoneList）
        /// </summary>
        [Obsolete]
        public string Telphone { get; set; }

        /// <summary>
        ///商户电话列表
        /// </summary>
        public List<TelPhone> TelphoneList { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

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
        /// 是否有买单
        /// </summary>
        public bool HasResv { get; set; }

        /// <summary>
        /// 买单url
        /// </summary>
        public string MallcooPayHomeUrl { get; set; }

        /// <summary>
        /// 买单描述
        /// </summary>
        public string ResvDes { get; set; }

        /// <summary>
        /// 是否有排号
        /// </summary>
        public bool HasQueue { get; set; }

        /// <summary>
        /// 是否有订座
        /// </summary>
        public bool HasBook { get; set; }

        /// <summary>
        /// 是否有积分换礼
        /// </summary>
        public Boolean HasGift { get; set; }

        /// <summary>
        /// 营业时间
        /// </summary>
        public string BusinessHours { get; set; }
        /// <summary>
        /// 是否有点菜
        /// </summary>
        public bool HasOrderDishes { get; set; }

        /// <summary>
        /// 关联（优惠活动团购等）
        /// </summary>
        public List<ProData> ProList { get; set; }

        /// <summary>
        /// 是否开启评论
        /// </summary>
        public bool IsComment { get; set; }

        /// <summary>
        /// 人均消费
        /// </summary>
        public double PerCost { get; set; }

        /// <summary>
        /// 是否有地图
        /// </summary>
        public bool HasMap { get; set; }

        /// <summary>
        /// 排序字段、权重
        /// </summary>
        public int Rank { get; set; }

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


        #region 商户分享文案
        /// <summary>
        /// 分享图片
        /// </summary>
        public string SPhoto { get; set; }

        /// <summary>
        /// 转发标题
        /// </summary>
        public string STitle { get; set; }

        /// <summary>
        /// 转发内容
        /// </summary>
        public string SContent { get; set; }

        public string MallName { get; set; }
        #endregion

        #region 轮播图
        /// <summary>
        /// 头图列表
        /// </summary>
        public List<string> Photos { get; set; }
        /// <summary>
        /// 是否支持轮播轮播
        /// </summary>
        public bool IsSupportCarousel { get; set; }
        /// <summary>
        /// 轮播频率
        /// </summary>
        public int CarouselFrequency { get; set; }

        #endregion
        public ShopModel()
        {
            HasMap = false;
            ProList = new List<ProData>();
        }
    }

    /// <summary>
    /// 关联（优惠活动团购等）
    /// </summary>
    public class ProData
    {
        /// <summary>
        /// 关联（优惠活动团购等）ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 关联（优惠活动团购等）Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商户、商场的优惠活动团购类型
        /// </summary>
        public ShopPromotionType Type { get; set; }

        /// <summary>
        /// 关联（优惠活动团购等）有效期时间（2016.3.12-2016.5.22）
        /// </summary>
        public string Time { get; set; }
    }

    #region 增加商铺楼层多对多关系
    /// <summary>
    ///商户实体类
    /// </summary>
    public class ShopFloor
    {
        /// <summary>
        /// 楼层系统id
        /// </summary>
        public int FloorID;

        /// <summary>
        /// 所在楼层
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
        /// 初始化默认值
        /// </summary>
        public ShopFloor()
        {
            InnerLocationX = 0;
            InnerLocationY = 0;
        }
    }
    #endregion

    #region 获取列表
    /// <summary>
    /// 商户列表参数
    /// </summary>
    public class GetShopListRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        /// <summary>
        /// 关键字搜索
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        public int? BlockID { get; set; }

        /// <summary>
        /// 楼层ID（真实数据也有可能是0值）
        /// </summary>
        public int? FloorID { get; set; }

        /// <summary>
        /// 一级业态
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 标签
        /// </summary>
        public string Tag { get; set; }

        /// <summary>
        /// 排序字段,1:默认排序; 2：点赞最多; 3：优惠优先; 4：团购优先; 5：活动优先; 6:名称A-Z; 7：名称Z-A
        /// </summary>
        public int OrderField { get; set; }

        public int PageIndex = 1;

        public int PageSize = 10;
        ///// <summary>
        ///// 名称
        ///// </summary>
        //public string Name { get; set; }
        ///// <summary>
        ///// 补充名称(门店名称)(别名)
        ///// </summary>
        //public string SecondaryName { get; set; }
        ///// <summary>
        /////拼音
        ///// </summary>
        //public string PinYin { get; set; }
        ///// <summary>
        ///// 业态名称 二级
        ///// </summary>
        //public string SubCommercialTypeName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID.ToString());
        }
    }

    public class GetShopListModel
    {
        /// <summary>
        /// 是否有地图
        /// </summary>
        public bool HasMap { get; set; }

        public List<ShopModel> ShopList { get; set; }

        public GetShopListModel()
        {
            HasMap = false;
            ShopList = new List<ShopModel>();
        }
    }

    /// <summary>
    /// 商户列表结果
    /// </summary>
    public class GetShopListResponse : ResponseModel<GetShopListModel>
    {
    }
    #endregion


    #region 获取详情
    /// <summary>
    /// 商户详情参数
    /// </summary>
    public class GetShopRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// ShopID
        /// </summary>
        public long ID { get; set; }

        public long MallID { get; set; }
        /// <summary>
        /// 访问来源，微信或者支付宝等
        /// </summary>
        public long Source { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID.ToString());
        }
    }

    /// <summary>
    /// 商户详情参数
    /// </summary>
    public class GetMovieShopRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// ShopID
        /// </summary>
        public long ID { get; set; }

        public long MovieID { get; set; }

        public int Time { get; set; }

        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID.ToString());
        }
    }

    /// <summary>
    /// 商户详情结果
    /// </summary>
    public class GetShopResponse : ResponseModel<ShopModel>
    {

    }
    #endregion

    #region 商户收藏
    /// <summary>
    /// 商户收藏参数
    /// </summary>
    public class GetFavouriteListRequest : RequestModel
    {
        public long MallID { get; set; }

        public long UserID { get; set; }

        public FavoriteType Type { get; set; }

        /// <summary>
        /// 排序字段，可空。1：按收藏时间 CreateTime 倒序；为空不排序
        /// </summary>
        public int? OrderField { get; set; }

        public int PageIndex = 1;

        public int PageSize = 10;
    }
    #endregion

    #region 优惠和团购简略信息

    public class PModel
    {
        /// <summary>
        /// 标识
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 优惠开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 优惠结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 按照规定格式展示开始和结束时间（冗余）
        /// </summary>
        public string TimeShow { get; set; }
        /// <summary>
        /// 头图
        /// </summary>
        public string HeadImage { get; set; }
    }

    public class GModel
    {
        /// <summary>
        /// 标识
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 图片路径
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 团购市场价
        /// </summary>
        public double MarketPrice { get; set; }

        /// <summary>
        /// 团购实际价格
        /// </summary>
        public double Price { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public long BeginTime { get; set; }
        /// <summary>
        /// 库存
        /// </summary>
        public int Stock { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public long EndTime { get; set; }
        /// <summary>
        /// 团购类型
        /// </summary>
        public int TuanType { get; set; }
        /// <summary>
        /// 已购买人数
        /// </summary>
        public int TotalSaled { get; set; }
        /// <summary>
        /// 是否隐藏预设购买人数
        /// </summary>
        public bool IsHidePresetBuy { get; set; }
        public bool IsAllowScoreDeduct { get; set; }
        public bool? IsAllowDynamicDeduct { get; set; }
        public decimal TuanPayAmount { get; set; }
        public long TuanPayScore { get; set; }
        public decimal GroupPayAmount { get; set; }
        public long GroupPayScore { get; set; }
        public decimal GroupMasterPayAmount { get; set; }
        public long GroupMasterPayScore { get; set; }
        public bool? IsCompatFullScore { get; set; }
        public MemberCardDiscountEntity MemberCardDiscountParams { get; set; }



    }

    /// <summary>
    /// 会员等级优惠参数
    /// </summary>
    public class MemberCardDiscountEntity
    {
        /// <summary>
        /// 是否开启限购
        /// </summary>
        public bool IsOpenMemberLevelDiscount { get; set; }

        /// <summary>
        /// 付费会员优惠
        /// </summary>
        public List<MallCardDiscountEntity> PaidMemberCardDiscount { get; set; }

        /// <summary>
        /// 会员优惠
        /// </summary>
        public List<MallCardDiscountEntity> MallCardDiscount { get; set; }
    }

    public class MallCardDiscountEntity
    {
        /// <summary>
        /// 会员等级Id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 会员等级名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 市场价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 需支付积分
        /// </summary>
        public long PayScore { get; set; }

        /// <summary>
        /// 需支付金额
        /// </summary>
        public decimal PayAmount { get; set; }
    }

    public class PGModelIndex
    {
        ///// <summary>
        ///// 该商户当前拥有的团购条数
        ///// </summary>
        //public int GroupCount { get; set; }

        ///// <summary>
        ///// 该商户当前拥有的优惠条数
        ///// </summary>
        //public int PromotionCount { get; set; }

        /// <summary>
        /// 优惠列表
        /// </summary>
        public List<PModel> PModelList { get; set; }

        /// <summary>
        /// 活动列表
        /// </summary>
        public List<PModel> AModelList { get; set; }

        /// <summary>
        /// 团购列表
        /// </summary>
        public List<GModel> GModelList { get; set; }
    }


    public class PGResponse : ResponseModel<PGModelIndex>
    {

    }

    #endregion
}
