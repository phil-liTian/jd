using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CustomPage
{
    public class CustomPageDataRequest : BaseRequest
    {
        public long MallId { get; set; }
        public string Name { get; set; }

        public override string GetSearchKey()
        {
            return $"mid:{MallId},name:{Name}";
        }
    }
    public class CSHJParkFusionPageRequest : CustomPageDataRequest
    {
        public CSHJParkFusionPageRequest()
        {
            Name = "CSHJParkFusionPage";
        }
    }
}
