using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Custom.ClientApp.Service.ContractModel.Baidu
{
    public class BaiduParkingRequest : BaseRequest
    {
        public long MallID { get; set; }
        public string Mobile { get; set; }
        public string RedirectUrl { get; set; }
        public override string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{Mobile}";
        }
    }
}
