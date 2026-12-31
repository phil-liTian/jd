using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.ThirdPlatform
{
    /// <summary>
    /// 第三方平台
    /// </summary>
    public interface IThirdPlatform
    {
        /// <summary>
        /// 第三方平台类型
        /// </summary>
        /// <returns></returns>
        ProductSource3TP  GetProductSource();

        /// <summary>
        /// 获取第三方账户余额
        /// </summary>
        /// <returns></returns>
        Task<Result<string>> GetAccountBalance();

    }
}
