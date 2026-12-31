using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 大礼包
    /// </summary>
    public class UserGiftPackageCModel
    {
        public long MallID { get; set; }

        public long UserID { get; set; }
        /// <summary>
        /// 大礼包类型
        /// </summary>
        public GiftPackageType GiftPackageType { get; set; }
        /// <summary>
        /// 大礼包名称
        /// </summary>
        public string GiftPackageName { get; set; }
        /// <summary>
        /// 大礼包ID
        /// </summary>
        public long GiftPackageID { get; set; }
        /// <summary>
        /// 大礼包关联优惠ID
        /// </summary>
        public long GiftPackageRefID { get; set; }
        /// <summary>
        /// 是否已领取
        /// </summary>
        public bool IsGet { get; set; }
    }

    public class GetUserGiftPackageRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 礼包类型
        /// </summary>
        public GiftPackageType? GiftPackageType { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class GetUserGiftPackageResponse : ResponseModel<List<UserGiftPackageCModel>>
    {

    }
}
