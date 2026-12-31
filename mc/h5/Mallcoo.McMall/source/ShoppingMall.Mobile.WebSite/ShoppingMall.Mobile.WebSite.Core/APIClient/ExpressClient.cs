using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Mobile.WebSite.Core.APIClient
{
    public static class ExpressClient
    {
        /// <summary>
        /// 获取提货券
        /// </summary>
        /// <param name="orderID">订单Id</param>
        /// <returns></returns>
        public static ResponseModel<ExpressList> Express_GetList(long orderID)
        {
            var data = new Dictionary<string, string>();
            data.Add("orderID", orderID.ToString());
            return ClientAppAPIClient.GetInstance.Invoke<ResponseModel<ExpressList>>(ClientAPIUrlConfig.Express_GetList, data);
        }
    }
}
