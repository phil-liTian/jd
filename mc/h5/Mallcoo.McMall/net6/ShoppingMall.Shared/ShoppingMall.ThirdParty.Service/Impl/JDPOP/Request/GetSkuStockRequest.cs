using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDPOP.Request
{
    /// <summary>
    /// 获取库存状态
    /// </summary>
    public class GetSkuStockRequest
    {

        public List<SkuQuantityInfo> skuQuantityList { get; set; }

        public addressInfo address { get; set; }

        public GetSkuStockRequest()
        {
            address=new addressInfo();
            skuQuantityList = new List<SkuQuantityInfo>();
        }
    }

    public class SkuQuantityInfo
    {

        public string skuId { get; set; }

        public int quantity { get; set; }
    }

    public class addressInfo
    {
        /// <summary>
        /// 京东标准省ID，若使用国标地址固定传0
        /// </summary>
        public long provinceId { get; set; }
        /// <summary>
        /// 京东标准市ID，若使用国标地址固定传0
        /// </summary>
        public long cityId { get; set; }
        /// <summary>
        /// 京东标准县ID，若使用国标地址固定传0
        /// </summary>
        public long countyId { get; set; }
        /// <summary>
        /// 京东标准镇ID，若使用国标地址固定传0
        /// </summary>
        public long townId { get; set; }

        /// <summary>
        /// 详细全地址信息，必须传入 北京市大兴区亦庄凯恩帝数控2号楼
        /// </summary>
        public string detailAddress { get; set; }
    }
}
