using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mc.Custom.ClientApp.Service.ContractModel.BJSKP
{
    public class GetQRCodeResponse : ResponseModel<GetQRCodeModel>
    {
    }
    public class GetQRCodeModel
    {
        [XmlElement("QRCode")]
        public string QRCode { get; set; }
        [XmlElement("expires_in")]
        public string ValidityTime { get; set; }

        public string CardNo { get; set; }

        public string CardTitle { get; set; }
    }
    

}
