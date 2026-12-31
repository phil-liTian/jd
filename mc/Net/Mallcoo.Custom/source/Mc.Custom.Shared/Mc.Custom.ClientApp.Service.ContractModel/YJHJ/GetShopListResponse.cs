using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YJHJ
{
    public class GetShopListResponse : ResponseModel<List<ShopInfoModel>>
    {

    }

    public class ShopInfoModel
    {
        //
        // 摘要:
        //     楼层系统id
        public int FloorID;
        //
        // 摘要:
        //     所在楼层
        public string FloorName;

        //
        // 摘要:
        //     是否有团购
        //public bool HasGroupon { get; set; }
        //
        // 摘要:
        //     优惠名称
        //public string PromotionName { get; set; }
        ////
        //// 摘要:
        ////     营业状态：营业中|1，停止营业|2，装修中|3,即将开业|4
        //public ShopOperatingStatus OpStatus { get; set; }
        //
        // 摘要:
        //     营业时间
        //public string BusinessHours { get; set; }
        ////
        // 摘要:
        //     营业面积
        //public double Area { get; set; }
        ////
        //// 摘要:
        ////     商户状态
        //public ShopStatus Status { get; set; }
        //
        // 摘要:
        //     铺位号
        public string DoorNo { get; set; }
        //
        // 摘要:
        //     人均
        //public double PerCost { get; set; }
        ////
        //// 摘要:
        ////     商户电话列表
        //public List<TelPhone> TelphoneList { get; set; }
        //
        // 摘要:
        //     是否有活动
        //public bool HasActivity { get; set; }
        //
        // 摘要:
        //     简介
        public string Desc { get; set; }
        ////
        //// 摘要:
        ////     修改时间
        //public DateTime UpdateTime { get; set; }
        ////
        //// 摘要:
        ////     卡优惠结束时间
        //public DateTime? PromotionEndTime { get; set; }
        ////
        //// 摘要:
        ////     卡优惠内容
        //public string PromotionInfo { get; set; }
        ////
        //// 摘要:
        ////     商户模式
        //public ShopMode ShopMode { get; set; }
        //
        // 摘要:
        //     地址
        public string Address { get; set; }
        //
        // 摘要:
        //     是否积分商户
        //public bool IsBonusShop { get; set; }
        //
        // 摘要:
        //     电话
        //public string Phone { get; set; }
        //
        // 摘要:
        //     是否有优惠
        //public bool HasPromotion { get; set; }
        ////
        //// 摘要:
        ////     商铺和楼层多对多关系列表
        //public List<ShopFloor> ShopFloorList { get; set; }
        //
        // 摘要:
        //     街区名称
        //public string BlockName { get; set; }
        ////
        //// 摘要:
        ////     商场ID
        //public long MallID { get; set; }
        ////
        //// 摘要:
        ////     商场名称
        //public string MallName { get; set; }
        //
        // 摘要:
        //     商户ID
        public long ShopID { get; set; }
        //
        // 摘要:
        //     商户名称
        public string ShopName { get; set; }
        //
        //// 摘要:
        ////     ShopCode(Crm)
        //public string ShopCode { get; set; }
        ////
        //// 摘要:
        ////     补充名称(门店名称)(别名)
        //public string SecondaryName { get; set; }
        //
        // 摘要:
        //     拼音
        //public string PinYin { get; set; }
        ////
        //// 摘要:
        ////     商户类型：1普通,2餐饮,3影院,4KTV,5冰场
        //public int ShopType { get; set; }
        //
        // 摘要:
        //     Logo
        public string Logo { get; set; }
        //
        // 摘要:
        //     商户、品牌宣传图片(头图)
        public string Photo { get; set; }
        //
        // 摘要:
        //     标签
        //public List<string> TagList { get; set; }
        //
        // 摘要:
        //     业态ID 一级
        public int CommercialTypeID { get; set; }
        //
        // 摘要:
        //     业态名称 一级
        public string CommercialTypeName { get; set; }
        //
        // 摘要:
        //     业态ID 二级
        public int SubCommercialTypeID { get; set; }
        //
        // 摘要:
        //     业态名称 二级
        public string SubCommercialTypeName { get; set; }
        ////
        //// 摘要:
        ////     业态颜色值
        //public string CategoryColor { get; set; }
        ////
        //// 摘要:
        ////     街区ID
        //public int BlockID { get; set; }
        ////
        //// 摘要:
        ////     主数据系统商家id
        //public string MainID { get; set; }
        ////
        //// 摘要:
        ////     角标
        //public string Corner { get; set; }

        public int Rank { get; set; }
    }


    public class ShopListResponse : ResponseModel<ShopListModelResponse>
    {

    }

    public class ShopListModelResponse
    {
        public int bizCode { get; set; }
        public string msg { get; set; }
        public ShopListModel data { get; set; }
    }

    public class ShopListModel
    {
        public int pageIndex { get; set; }
        public int pageSize { get; set; }
        public int totalCount { get; set; }
        public List<ShopInfo> data { get; set; }
    }

    public class ShopInfo
    {
        public int? id { get; set; }
        public string name { get; set; }
        public string secondaryName { get; set; }
        //public string searchNum { get; set; }
        public string shopCode { get; set; }
        public int? mallId { get; set; }
        //public string pinYin { get; set; }
        public int? commercialTypeId { get; set; }
        public string commercialTypeName { get; set; }
        public int? subCommercialTypeId { get; set; }
        public string subCommercialTypeName { get; set; }
        //public int shopType { get; set; }
        //public int shopMode { get; set; }
        //public int shopLeaseType { get; set; }
        public string logo { get; set; }
        public string photo { get; set; }
        //public string phone { get; set; }
        public string desc { get; set; }
        //public int perCost { get; set; }
        //public int opStatus { get; set; }
        //public string businessHours { get; set; }
        //public int blockId { get; set; }
        //public string blockName { get; set; }
        public int? floorId { get; set; }
        public int? rank { get; set; }
        //public int praiseSum { get; set; }
        //public int? commentCount { get; set; }
        //public bool hasPromotion { get; set; }
        //public bool hasActivity { get; set; }
        //public bool hasGroupon { get; set; }
        //public string corner { get; set; }
        //public string conerColor { get; set; }
        public string doorNo { get; set; }
        //public string area { get; set; }
        public string address { get; set; }
        //public string promotionEndTime { get; set; }
        //public string promotionInfo { get; set; }
        //public int status { get; set; }
        //public bool shelfOff { get; set; }
        //public bool hasOrderDishes { get; set; }
        //public string refId { get; set; }
        //public string updateTime { get; set; }
        //public string mainId { get; set; }
    }




}
