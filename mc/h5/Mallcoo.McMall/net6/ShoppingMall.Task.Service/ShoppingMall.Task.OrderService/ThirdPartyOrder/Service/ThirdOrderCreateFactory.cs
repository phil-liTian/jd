using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ThirdPartyOrder.Service
{
    /// <summary>
    /// 第三方订单创建 工厂
    /// </summary>
    public class ThirdOrderCreateFactory
    {
        #region GetInstance
        private static Lazy<ThirdOrderCreateFactory> _instance = new Lazy<ThirdOrderCreateFactory>(() => new ThirdOrderCreateFactory());
        public static ThirdOrderCreateFactory GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion


        /// <summary>
        /// 获取实例
        /// </summary>
        /// <param name="source3TP"></param>
        /// <returns></returns>
        public ThirdOrderCreateAbstract GetService(ProductSource3TP source3TP) {
            switch (source3TP)
            {
                case ProductSource3TP.Fulu:
                    return FuluOrderCreateService.GetInstance;
                case ProductSource3TP.ChengQuan:
                    return ChengQuanOrderCreateService.GetInstance;
                case ProductSource3TP.JDJingXuan:
                    return JDJingXuanOrderCreateService.GetInstance;
                default:
                    return null;
            }

        }

        public ThirdOrderCreateAbstract GetAsfService(ProductSource3TP source3TP) {
            switch (source3TP)
            {
                case ProductSource3TP.JDJingXuan:
                    return JDJingXuanOrderCreateService.GetInstance;
                default:
                    return null;
            }
        }
    }
}
