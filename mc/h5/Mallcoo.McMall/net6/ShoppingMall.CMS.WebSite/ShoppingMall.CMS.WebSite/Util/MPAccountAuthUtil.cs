using Org.BouncyCastle.Asn1.Ocsp;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.BusinessModel;
using System.Data.Entity.Validation;

namespace ShoppingMall.CMS.WebSite.Util
{
    public class MPAccountAuthUtil
    {

        /// <summary>
        /// 判断当前用户是否在权限配置中
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static bool CheckInAccountAuth(long mallId)
        {
            try
            {
                var res = CMSAPIClient._client.Post<object, Result<bool>>(string.Format(CMSAPIUrlConfig.MallConfig_CheckInAccountAuth, mallId), null);
                return res.Data;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
