using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    /// <summary>
    /// 查询商品运费接口返回Model
    /// </summary>
    public class FreightQueryModel
    {

        /// <summary>
        /// 基础运费
        /// </summary>
        public decimal baseFreight;

        /// <summary>
        /// 偏远地区收取运费SKU
        /// </summary>
        public List<long> remoteRegionSkuIdList;


        /// <summary>
        /// 运费总计
        /// </summary>
        public decimal totalFreight;

        /// <summary>
        /// 偏远地区运费
        /// </summary>
        public decimal remoteRegionFreight;

        /// <summary>
        /// 续重运费
        /// </summary>
        public decimal continueWeightFreight;
    }
}
