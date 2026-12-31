using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ServiceModel
{
    public class UpdateShopResponseModel
    {
        /// <summary>
        /// mc
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// crm
        /// </summary>
        public string CrmShopID { get; set; }
    }
}
