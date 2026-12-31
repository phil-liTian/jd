using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.ThirdProductSync
{
    /// <summary>
    /// 第三方商品导入工厂
    /// </summary>
    public class ThirdProductFactory
    {
        #region GetInstance

        private static Lazy<ThirdProductFactory> _instance = new Lazy<ThirdProductFactory>(() => new ThirdProductFactory());
        public static ThirdProductFactory GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        private ThirdProductFactory()
        { }
        #endregion

        /// <summary>
        /// 获取Service
        /// </summary>
        /// <param name="source3TP"></param>
        /// <returns></returns>
        public IThirdProductService GetService(ProductSource3TP source3TP)
        {
            IThirdProductService thirdProductService = null;
            switch (source3TP)
            {
                   
                case ProductSource3TP.RMIS:
                    thirdProductService = RMISProductService.GetInstance;
                    break;
                case ProductSource3TP.Fulu:
                    thirdProductService=FuluProductService.GetInstance;
                    break;
                default:
                    break;
            }

            return thirdProductService;
        }
    }
}
