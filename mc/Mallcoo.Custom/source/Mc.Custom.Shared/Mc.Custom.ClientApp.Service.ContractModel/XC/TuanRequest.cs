using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    public class BrandActivityRequest: BaseMallIdRequest
    {
        /// <summary>
        /// 分页信息
        /// </summary>
        public PageModel PageInfo { get; set; }
    }

    /// <summary>
    /// 团购商品数据
    /// </summary>
    public class TuanRequest: BaseMallIdRequest
    {
        /// <summary>
        /// 商铺id
        /// </summary>
        public long ShopId { get; set; }
        public override string GetSearchKey()
        {
            return $"ShopId:{ShopId}"+ base.GetSearchKey();
        }
    }
}
