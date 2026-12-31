using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT
{
    /// <summary>
    /// 京东开普勒帮助类
    /// </summary>
    public class JDCPTUtil
    {
        /// <summary>
        /// 根据商品第三方渠道类别，获取对应的接口类别
        /// </summary>
        /// <param name="productSource3TP"></param>
        /// <returns></returns>
        public static ThirdApiType GetByProductSource3tp(ProductSource3TP productSource3TP)
        {
            switch (productSource3TP)
            {
                case ProductSource3TP.JDCPT:
                    return ThirdApiType.JDCPT;
                case ProductSource3TP.JDWorldwide:
                    return ThirdApiType.JDWorldwide;
                default:
                    return ThirdApiType.JDCPT;
            }
        }
    }
}
