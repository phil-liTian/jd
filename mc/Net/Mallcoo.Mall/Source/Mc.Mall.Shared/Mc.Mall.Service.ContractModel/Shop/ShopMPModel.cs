using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{

    /// <summary>
    /// 商户
    /// </summary>
    public class ShopMPModel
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

        /// <summary>
        /// 商户状态
        /// </summary>
        public Status Status { get; set; }

    }


    #region 获取列表
    /// <summary>
    /// 商户列表参数
    /// </summary>
    public class GetShopListWithTotalRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户类型 1|普通商户，非餐饮影院ktv 2|餐饮  3|影院  4|KTV  5|冰场
        /// </summary>
        public ShopType? ShopType { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        public string Keyword;

        /// <summary>
        /// 页数
        /// </summary>
        public int PageIndex = 1;

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize = 10;

        
    }

    public class GetShopListWithTotalModel
    {
        /// <summary>
        /// 商户列表
        /// </summary>
        public List<ShopMPModel> ShopList { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public long Count { get; set; }


    }

    /// <summary>
    /// 商户列表结果
    /// </summary>
    public class GetShopListWithTotalResponse : ResponseModel<GetShopListWithTotalModel>
    {
    }
    #endregion


}
