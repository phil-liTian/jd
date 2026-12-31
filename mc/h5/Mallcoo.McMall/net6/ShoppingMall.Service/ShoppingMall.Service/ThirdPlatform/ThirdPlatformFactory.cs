using ShoppingMall.ContractModel;
using ShoppingMall.Enum;
using ShoppingMall.Service.ThirdPlatform.Param;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.ThirdPlatform
{
    public class ThirdPlatformFactory
    {
        #region GetInstance
        private static Lazy<ThirdPlatformFactory> _lazy = new Lazy<ThirdPlatformFactory>(() => { return new ThirdPlatformFactory(); });
        public static ThirdPlatformFactory GetInstance
        {
            get { return _lazy.Value; }
        }
        private ThirdPlatformFactory() { }

        #endregion



        private Dictionary<ProductSource3TP, IThirdPlatformService> serviceMap = new Dictionary<ProductSource3TP, IThirdPlatformService>
        {
            { ProductSource3TP.JDJingXuan,JDJingXuanService.GetInstance}
        };


        public async Task<ResponseModel> OrderPreCheck(ThirdOrderCheckParam param) {

            if (!serviceMap.ContainsKey(param.ProductSource3TP)) {
                return ResponseModel.Success();
            }

            return await serviceMap[param.ProductSource3TP].OrderPreCheck(param);
        }

    }
}
