using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.AppStore.ClientApp.Service.ContractModel
{
	/// <summary>
	/// 联系人信息
	/// </summary>
	public class ContactInfoRequest : RequestModel 
    {
        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
    }
}
