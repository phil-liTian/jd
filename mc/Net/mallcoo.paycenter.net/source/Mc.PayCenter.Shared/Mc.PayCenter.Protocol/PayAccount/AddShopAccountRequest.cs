using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 添加商户请求参数
    /// </summary>
    public class AddShopAccountRequest : RequestModel, ISearchKey, IRequestValidate
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        ///商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// Key值
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return ShopId.ToString();
        }

        /// <summary>
        /// 校验参数
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (ShopId <= 0 || MallId<=0)
            {
                return false;
            }
            return true;
        }
    }
}
