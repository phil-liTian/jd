using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.SGT
{

    public class SGTMallRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
    public class MallFloorResponse : ResponseModel<List<MallFloorInfoModel>>
    {

    }

    public class MallFloorInfoModel
    {
        //
        // 摘要:
        //     楼层编号
        public int ID;
        //
        // 摘要:
        //     楼层
        public string Name;
        //
        // 摘要:
        //     楼层业态，多个以/分隔
        public string Tag;

    }

    public class MallShopListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 业态分类ID
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 二级业态分类ID
        /// </summary>
        public long SubCategoryID { get; set; }

        /// <summary>
        /// 楼层ID
        /// </summary>
        public string FloorID { get; set; }
        /// <summary>
        /// 搜索KEY
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// 排序方式
        /// </summary>
        public long OrderField { get; set; } = 1;
        /// <summary>
        /// 页码
        /// </summary>
        public int pageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据量
        /// </summary>
        public int pageSize { get; set; } = 10;

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }



    public class MallShopListResponse : ResponseModel<MallShopListInfoModel>
    {

    }



    public class MallShops
    {
        public long m { get; set; }
        public MallShopListModel d { get; set; }
    }
    public class MallShopListModel
    {
        public List<MallShoplist> ShopList { get; set; }
        public List<MallShoplist> FoodList { get; set; }

    }
    /// <summary>
    /// 商户列表
    /// </summary>
    public class MallShopListInfoModel
    {
        public long PageCount { get; set; }
        public List<MallShoplist> ShopList { get; set; }
    }
    /// <summary>
    /// 商户信息
    /// </summary>
    public class MallShoplist
    {
        public string FloorID { get; set; }
        public int ID { get; set; }
        public string Name { get; set; }
        public string PinYin { get; set; }
        public int CommercialTypeID { get; set; }
        public string CommercialTypeName { get; set; }
        public int SubCommercialTypeID { get; set; }
        public string SubCommercialTypeName { get; set; }
        public int ShopQueueStatus { get; set; } = -1;
        public string FloorName { get; set; }
        public string DoorNo { get; set; }
        public string AddressExt { get; set; }
        public string Logo { get; set; }
        public string Telphone { get; set; }
        /// <summary>
        ///商户电话列表
        /// </summary>
        public List<TelPhone> TelphoneList { get; set; }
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
    /// <summary>
    /// 美食商户排号信息
    /// </summary>
    public class MallCatesLine
    {
        public long m { get; set; }
        public MallCatesLineModel d { get; set; }
    }
    public class MallCatesLineModel
    {
        public bool IsQueue { get; set; }
        public long MallID { get; set; }
        public List<ShopQueueStatusList> ShopQueueStatusList { get; set; }
    }
    /// <summary>
    /// 商户排号信息
    /// </summary>
    public class ShopQueueStatusList
    {
        public bool IsVipQueue { get; set; }
        public string QueueUnit { get; set; }
        //SeatModelList: []
        public long ShopID { get; set; }
        public int ShopQueueStatus { get; set; }
    }

    /// <summary>
    /// 商场会员权益 卡等级对应卡权益
    /// </summary>
    public class MallMemberPrivilegeResponse : ResponseModel<List<MallMemberCardInfo>>
    {

    }
    public class MallMemberCardInfo
    {
        //
        // 摘要:
        //     会员卡等级 [0~10 数字越大等级越高]
        public int CardLevel { get; set; }
        //
        // 摘要:
        //     第三方卡关联代码
        public string Code { get; set; }
        /// <summary>
        /// 卡图片
        /// </summary>
        public string Photo { get; set; }
        //
        // 摘要:
        //     会员卡名称
        public string Title { get; set; }
        //
        // 摘要:
        //     会员卡ID
        public long MemberCardConfigID { get; set; }
        //
        // 摘要:
        //     特权列表
        public List<MemberprivilegeItemModel> MemberPrivilegeItemList { get; set; }

    }

    public class MemberprivilegeItemModel
    {
        //
        // 摘要:
        //     主标题
        public string MainTitle { get; set; }
        //
        // 摘要:
        //     副标题
        public string SubTitle { get; set; }
        //
        // 摘要:
        //     特权详情
        public string Detail { get; set; }

    }

    
}
