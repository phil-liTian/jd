using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.DFXTD
{
    public class DFXTDShopRequest:BaseMallIdRequest
    {
        public string RefID { get; set; }
    }
    public class DFXTDShopListRequest : BaseMallIdRequest
    {
      public List<string> ShopIds { get; set; }
    }
}
