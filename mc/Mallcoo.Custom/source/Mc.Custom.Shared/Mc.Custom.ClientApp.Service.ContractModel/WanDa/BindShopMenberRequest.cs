using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WanDa
{
    /// <summary>
    /// 用户授权商铺请求报文
    /// </summary>
    public class BindShopMenberRequest: BaseMallIdUIDRequest
    {
        /// <summary>
        ///商铺id
        /// </summary>
        public long ShopId { get; set; }
        public override string verify()
        {
            if (ShopId <= 0)
            {
                return "商铺id必须大于0";
            }
            return base.verify();
        }
    }
}
