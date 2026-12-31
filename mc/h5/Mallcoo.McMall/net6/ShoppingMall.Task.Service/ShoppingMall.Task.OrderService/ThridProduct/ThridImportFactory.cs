using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.RMIS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ThridProduct
{
    /// <summary>
    /// 第三方商品导入工厂
    /// </summary>
    public class ThridImportFactory
    {
        #region GetInstance

        private static Lazy<ThridImportFactory> _instance = new Lazy<ThridImportFactory>(() => new ThridImportFactory());
        public static ThridImportFactory GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion


        /// <summary>
        /// 获取Service
        /// </summary>
        /// <param name="source3TP"></param>
        /// <returns></returns>
        public ThridProductImportService GetService(ProductSource3TP source3TP)
        {
            ThridProductImportService thirdProductService = null;
            switch (source3TP)
            {

                case ProductSource3TP.XKCUN:
                    thirdProductService = XKCUNProductImportService.GetInstance;
                    break;
                case ProductSource3TP.Fulu:
                    thirdProductService = FuluProductImportService.GetInstance;
                    break;
                default:
                    break;
            }

            return thirdProductService;
        }
    }
}
