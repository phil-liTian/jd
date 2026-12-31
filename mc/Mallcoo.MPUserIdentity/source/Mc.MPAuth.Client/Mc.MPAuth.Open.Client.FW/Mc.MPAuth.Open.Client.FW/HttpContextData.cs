using Mc.MPAuth.Open.ContractModel;
using System.Web;

namespace Mc.MPAuth.Open.Client.FW
{
    /// <summary>
    /// 
    /// </summary>
    internal static class HttpContextData
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TokenKey = "_MPUserIdentity_Token";
        /// <summary>
        /// 
        /// </summary>
        public const string CMSUserKey = "_MPUserIdentity_MPUser";
        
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
    }
}