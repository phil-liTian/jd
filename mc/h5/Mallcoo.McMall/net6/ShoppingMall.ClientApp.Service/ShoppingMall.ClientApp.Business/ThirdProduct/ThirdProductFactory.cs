using ShoppingMall.ClientApp.Business.ThirdProduct.Service;
using ShoppingMall.Enum;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.ThirdProduct
{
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
        public ThirdProductFactory()
        {
            HandleDict.TryAdd(JdVopHandle.GetInstance.GetType(), JdVopHandle.GetInstance);
        }
        #endregion

        public  ConcurrentDictionary<ProductSource3TP, IThirdProductHandle> HandleDict { get; } = new ConcurrentDictionary<ProductSource3TP, IThirdProductHandle>();

    }
}
