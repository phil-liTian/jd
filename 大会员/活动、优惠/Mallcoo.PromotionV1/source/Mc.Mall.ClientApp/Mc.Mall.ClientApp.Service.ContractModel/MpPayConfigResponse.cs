using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class MpPayConfigResponse : ResponseModel<MpPayConfigModel>
    {
        
    }

    public class MpPayConfigModel
    {
        /// <summary>
        /// appid
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// appscret
        /// </summary>
        public string AppSecret { get; set; }
    }
}
