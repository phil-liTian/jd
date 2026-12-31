using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Shop
{
    public class GetShopListSearchResponse : ResponseModel<GetMallShopListItem>
    {

    }


    public class GetMallShopListItem
    {
        /// <summary>
        /// 是否有地图
        /// </summary>
        public bool HasMap { get; set; }

        public List<GetMallShopListItemModel> ShopList { get; set; }
    }

    public class GetMallShopListItemModel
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

        ///// <summary>
        ///// 商户类型
        ///// </summary>
        //public ShopType ShopType { get; set; }

        ///// <summary>
        ///// 商户模式
        ///// </summary>
        //public ShopMode ShopMode { get; set; }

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

        ///// <summary>
        ///// 商铺和楼层多对多关系列表
        ///// </summary>
        //public List<ShopFloor> ShopFloorList;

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

        ///// <summary>
        /////商户电话列表
        ///// </summary>
        //public List<TelPhone> TelphoneList { get; set; }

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
        /// 是否有排号
        /// </summary>
        public bool HasQueue { get; set; }

        /// <summary>
        /// 是否有订座
        /// </summary>
        public bool HasBook { get; set; }

        /// <summary>
        /// 营业时间
        /// </summary>
        public string BusinessHours { get; set; }
        /// <summary>
        /// 是否有点菜
        /// </summary>
        public bool HasOrderDishes { get; set; }

        ///// <summary>
        ///// 关联（优惠活动团购等）
        ///// </summary>
        //public List<ProData> ProList { get; set; }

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
    }
}
