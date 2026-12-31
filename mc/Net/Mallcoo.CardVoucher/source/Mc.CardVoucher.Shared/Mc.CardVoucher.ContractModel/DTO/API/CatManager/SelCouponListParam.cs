using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 查询券列表所需参数
    /// </summary>
    public class SelCouponListParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID【选传】
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID 【与商场对应】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int pageIndex { get; set; }

        /// <summary>
        /// 每页数据
        /// </summary>
        public int pageSize { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public SelCouponListParam()
        {
            pageIndex = 1;
            pageSize = 10;
        }

    }
}
