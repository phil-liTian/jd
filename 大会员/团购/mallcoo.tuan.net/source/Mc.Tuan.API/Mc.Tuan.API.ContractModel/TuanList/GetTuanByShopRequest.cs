using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Tuan.API.ContractModel.TuanList
{
    /// <summary>
    /// 根据商场ID与商家集合判断是否存在有效团购
    /// </summary>
    public class GetTuanByShopRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商家集合
        /// </summary>
        public List<long> ShopIDList { get; set; }

    }

    public class TuanByShopResponse : ResponseModel<List<TuanListByShopModel>>
    {

    }

    public class TuanListByShopModel
    {
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 是否存在有效团购
        /// </summary>
        public bool Exist { get; set; }
    }

}
