using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.Business.RpcClient.MpAuth
{
    /// <summary>
    /// 检查指定手机号的用户是否有权限 接口入参
    /// </summary>
    public class CheckHasPermissionRequest : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 权限点名称
        /// </summary>
        public string permissionName { get; set; }
    }
}
