using ShoppingMall.ClientApp.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 用户Token
    /// </summary>
    public class UserTokenService
    {
        /// <summary>
        /// 验证用户Token
        /// </summary>
        /// <param name="token"></param>
        /// <param name="mallID"></param>
        /// <returns>Result{是否成功, 用户ID}</returns>
        public Result<bool, long> Verify(string token, long mallID)
        {
            var data = Business.UserTokenBusiness.GetInstance.Verify(token, mallID);
            return data;
        }
    }
}
