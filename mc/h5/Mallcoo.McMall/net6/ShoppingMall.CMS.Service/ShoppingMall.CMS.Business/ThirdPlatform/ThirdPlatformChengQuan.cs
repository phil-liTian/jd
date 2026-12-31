using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.ThirdPlatform
{
    /// <summary>
    /// 橙券
    /// </summary>
    public class ThirdPlatformChengQuan : IThirdPlatform
    {

        #region GetInstance

        private static Lazy<ThirdPlatformChengQuan> _instance = new Lazy<ThirdPlatformChengQuan>(() => new ThirdPlatformChengQuan());
        public static ThirdPlatformChengQuan GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        public ProductSource3TP GetProductSource()
        {
            return ProductSource3TP.ChengQuan;
        }

        public async Task<Result<string>> GetAccountBalance()
        {
            var res = await CQGetBalanceService.GetInstance.Execute(new ThirdParty.Service.Impl.ChengQuan.Request.CQBaseRequest(), 0, "");
            if (res.code != ChengQuanBaseConfig.Success_Code)
            {
                return Result<string>.Error(CodeEnum.Error, "查询账户余额失败:" + res.message);
            }

            return Result<string>.Success((res.data?.balance ?? 0).ToString());

        }


    }
}
