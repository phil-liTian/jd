using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
//using CMSUserSModel = global::CMS.Auth.ServiceModel.CMSUserSModel;

namespace ShoppingMall.CMS.Service.HostWeb.Core
{
    /// <summary>
    /// HttpContextData
    /// </summary>
    public static class HttpContextData
    {
        /// <summary>
        /// DefaultParametersKey
        /// </summary>
        public const string DefaultParametersKey = "_DefaultParameters";
        /// <summary>
        /// TokenKey
        /// </summary>
        public const string TokenKey = "_Token";
        /// <summary>
        /// CMSUserKey
        /// </summary>
        public const string CMSUserKey = "_CMSUser";

        /// <summary>
        /// 默认参数
        /// </summary>
        public static Dictionary<string, string> DefaultParameters
        {
            get
            {
                if (HttpContext.Current.Items[DefaultParametersKey] == null)
                {
                    HttpContext.Current.Items[DefaultParametersKey] = new Dictionary<string, string>();
                }

                return HttpContext.Current.Items[DefaultParametersKey] as Dictionary<string, string>;
            }
            set
            {
                HttpContext.Current.Items[DefaultParametersKey] = value;
            }
        }

        /// <summary>
        /// 用户Token
        /// </summary>
        public static string Token
        {
            get
            {
                if (HttpContext.Current.Items[TokenKey] == null)
                {
                    return null;
                }
                else
                {
                    return (string)HttpContext.Current.Items[TokenKey];
                }
            }
            set
            {
                HttpContext.Current.Items[TokenKey] = value;
            }

        }

        /// <summary>
        /// 用户信息
        /// </summary>
        public static CMSUserSModel CMSUser
        {
            get
            {
                if (HttpContext.Current.Items[CMSUserKey] == null)
                {
                    return null;
                }
                else
                {
                    return (CMSUserSModel)HttpContext.Current.Items[CMSUserKey];
                }
            }
            set
            {
                HttpContext.Current.Items[CMSUserKey] = value;
            }

        }
    }
}
