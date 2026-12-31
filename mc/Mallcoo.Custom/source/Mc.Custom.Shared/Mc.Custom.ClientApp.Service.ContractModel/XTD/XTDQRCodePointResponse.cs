using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    public class XTDQRCodePointResponse : ResponseModel<XTDQRCodePointModel>
    {
        [IgnoreDataMember]
        public long MallID { get; set; }
        [IgnoreDataMember]
        public long UID { get; set; }
        [IgnoreDataMember]
        public string QRContent { get; set; }
        [IgnoreDataMember]
        public string ShopCode { get; set; }
        [IgnoreDataMember]
        public DateTime? ConsumeTime { get; set; }

    }
    public class XTDQRCodePointModel
    {
        public string Money { get; set; }
        public string ShopName { get; set; }
        public string Time { get; set; }
        public string Point { get; set; }
    }
}
