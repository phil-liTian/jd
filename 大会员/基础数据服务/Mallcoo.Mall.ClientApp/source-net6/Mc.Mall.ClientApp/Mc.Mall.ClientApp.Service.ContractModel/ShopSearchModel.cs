using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    #region 关键字搜索
    /// <summary>
    /// 商户
    /// </summary>
    public class ShopSearchModel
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
        /// 业态名称 二级
        /// </summary>
        public string SubCommercialTypeName { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        public long BlockID { get; set; }

        /// <summary>
        /// 所在ID
        /// </summary>
        public int FloorID { get; set; }

        /// <summary>
        /// 街区名称
        /// </summary>
        public string BlockName { get; set; }

        /// <summary>
        ///所在楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }

        /// <summary>
        /// 楼层list + 铺位号list
        /// </summary>
        public string AddressExt { get; set; }
    }

    /// <summary>
    /// 商户列表参数
    /// </summary>
    public class GetShopListSearchRequest : RequestModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 关键字搜索
        /// </summary>
        public string Key { get; set; }
    }

    /// <summary>
    /// 商户列表结果
    /// </summary>ResponseModel<List<ShopModel>>
    public class GetShopListSearchResponse : ResponseModel<List<ShopSearchModel>>
    {

    }
    #endregion
}
