using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel.Activity
{
    public class GetRemindRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

    }

    public class GetRemindResponse : ResponseModel<bool> { }
}
