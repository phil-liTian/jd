using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.HostWeb.Exceptions
{
    /// <summary>
    /// 
    /// </summary>
    public class NotHasPermissionException : Exception
    {
        /// <summary>
        /// 
        /// </summary>
        public PermissionType PermissionType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public NotHasPermissionException()
        { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="permissionType"></param>
        public NotHasPermissionException(string message, PermissionType permissionType)
            : base(message)
        {
            PermissionType = permissionType;
        }
    }
}
