using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public  class UpdateRemarksRequest : BaseIDRequest
    {

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
    }
}
