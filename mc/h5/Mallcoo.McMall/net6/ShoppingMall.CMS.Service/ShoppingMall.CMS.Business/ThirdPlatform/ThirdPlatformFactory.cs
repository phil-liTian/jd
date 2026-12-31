using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.ThirdPlatform
{
    public class ThirdPlatformFactory
    {
        #region GetInstance

        private static Lazy<ThirdPlatformFactory> _instance = new Lazy<ThirdPlatformFactory>(() => new ThirdPlatformFactory());
        public static ThirdPlatformFactory GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        public static Dictionary<ProductSource3TP, IThirdPlatform> DICT = new Dictionary<ProductSource3TP, IThirdPlatform> {
            { ProductSource3TP.JDVOP,ThirdPlatformJDVOP.GetInstance},
            { ProductSource3TP.ChengQuan,ThirdPlatformChengQuan.GetInstance},
        };

        /// <summary>
        /// 查询余额
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<Result<string>> GetAccountBalance(ProductSource3TP type) {

            if (!DICT.ContainsKey(type)) {
                return Result<string>.Error(CodeEnum.Error, "服务不可用");
            }
        
            return await DICT[type].GetAccountBalance();
        }

    }
}
