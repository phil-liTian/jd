using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.ThirdPlatform
{
    /// <summary>
    /// 京东vop
    /// </summary>
    public class ThirdPlatformJDVOP : IThirdPlatform
    {

        #region GetInstance

        private static Lazy<ThirdPlatformJDVOP> _instance = new Lazy<ThirdPlatformJDVOP>(() => new ThirdPlatformJDVOP());
        public static ThirdPlatformJDVOP GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        public ProductSource3TP GetProductSource()
        {
            return ProductSource3TP.JDVOP;
        }


        public async Task<Result<string>> GetAccountBalance()
        {
            await Task.CompletedTask;
            var res = JDVOPService.GetInstance.checkAccountBalance();
            if (!res.Success)
            {
                return Result<string>.Error(CodeEnum.Error, "查询账户余额失败");
            }
            return Result<string>.Success((res.Result?.balanceInfo?.remainLimit ?? 0).ToString());
        }


    }
}
