using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.AuthService.Client.Auth
{
    /// <summary>
    /// 
    /// </summary>
    public interface IAuthorize
    {
        /// <summary>
        /// 
        /// </summary>
        IdentityContext Identity { get; set; }
    }
}
