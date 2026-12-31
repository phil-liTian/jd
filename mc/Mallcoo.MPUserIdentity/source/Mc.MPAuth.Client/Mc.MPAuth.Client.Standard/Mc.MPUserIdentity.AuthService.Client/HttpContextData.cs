using Mc.MPUserIdentity.ContractModel;
using Microsoft.AspNetCore.Http;

namespace Mc.MPUserIdentity.AuthService.Client
{
    /// <summary>
    /// 
    /// </summary>
    public static class HttpContextData
    {
        #region HttpContext Current

        private static IHttpContextAccessor _accessor;
        public static Microsoft.AspNetCore.Http.HttpContext Current => _accessor.HttpContext;

        internal static void Configure(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }
        #endregion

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
                if (Current.Items[CMSUserKey] == null)
                {
                    return null;
                }
                else
                {
                    return (CMSUserSModel)Current.Items[CMSUserKey];
                }
            }
            set
            {
                Current.Items[CMSUserKey] = value;
            }

        }
        /// <summary>
        /// 用户Token
        /// </summary>
        public static string Token
        {
            get
            {
                if (Current.Items[TokenKey] == null)
                {
                    return null;
                }
                else
                {
                    return (string)Current.Items[TokenKey];
                }
            }
            set
            {
                Current.Items[TokenKey] = value;
            }

        }
    }
}