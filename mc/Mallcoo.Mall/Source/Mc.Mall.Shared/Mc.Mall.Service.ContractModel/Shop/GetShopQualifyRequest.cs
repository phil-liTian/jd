using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel.Shop
{
    /// <summary>
    /// 获取商家资质信息
    /// </summary>
    public class GetShopQualifyRequest:RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 查询类型【1:所有；2:企业信息；3:银行信息】
        /// </summary>
        public int SearchType { get; set; }
    }
}
