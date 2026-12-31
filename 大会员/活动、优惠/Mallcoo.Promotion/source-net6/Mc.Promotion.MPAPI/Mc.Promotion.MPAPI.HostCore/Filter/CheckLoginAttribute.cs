using Mc.MPUserIdentity.AuthService.Client.Mvc;

namespace Mc.Promotion.MPAPI.HostCore.Filter
{
    /// <summary>
    /// 登录验证
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class CheckLoginAttribute : CheckTokenAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        public CheckLoginAttribute(int order = 10)
            : base(true, order)
        {
        }
    }
}
