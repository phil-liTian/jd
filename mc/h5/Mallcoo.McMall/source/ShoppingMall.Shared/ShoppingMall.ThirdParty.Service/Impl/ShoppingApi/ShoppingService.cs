using ShoppingMall.ThirdParty.Service.Model.Shopping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingApi
{
    public class ShoppingService
    {
        #region GetInstance

        private static Lazy<ShoppingService> _instance = new Lazy<ShoppingService>(() => new ShoppingService());
        public static ShoppingService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        public ShoppingService()
        {
        }
        #endregion


        public ShoppingAppResponse<T> InvokeShoppingAppApi<T>(string url,string requestJson) where T : class, new()
        {
            return Common.CommonUtil.PostRequestWithHeader<ShoppingAppResponse<T>>(url, new Dictionary<string, string>(), requestJson, out string result);
        }

        public ShoppingAppResponse<T> InvokeShoppingCMSApi<T>(string url, string requestJson) where T : class, new()
        {
            return Common.CommonUtil.PostRequestWithHeader<ShoppingAppResponse<T>>(url, new Dictionary<string, string>(), requestJson, out string result);
        }

        public ShoppingCMSReponse InvokeShoppingCMSApi(string url, string requestJson) {
            return Common.CommonUtil.PostRequestWithHeader<ShoppingCMSReponse>(url, new Dictionary<string, string>(), requestJson, out string result);
        }
    }
}
