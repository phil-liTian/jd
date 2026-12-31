using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 保存用户生日信息接口入参
    /// </summary>
    public class SaveUserBirthdayRequest: RequestModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        public string Birthday { get; set; }
    }
}
