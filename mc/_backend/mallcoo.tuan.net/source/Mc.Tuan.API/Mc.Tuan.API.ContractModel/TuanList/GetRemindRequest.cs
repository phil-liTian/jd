using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Tuan.API.ContractModel.TuanList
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
