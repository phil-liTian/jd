using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.BI.Param
{
    public class FXBIRequestParam : BaseParam
    {
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string DateType { get; set; }
    }
}
