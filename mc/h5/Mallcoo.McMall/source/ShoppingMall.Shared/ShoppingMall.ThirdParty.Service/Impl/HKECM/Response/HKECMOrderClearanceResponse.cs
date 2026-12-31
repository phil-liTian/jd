using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ShoppingMall.ThirdParty.Service.Impl.HKECM.Response
{
    /// <summary>
    /// 海库ECM发货单清关状态返回体
    /// </summary>
    [XmlType("response")]
    public class HKECMOrderClearanceResponse : HKECMResponse
    {
    }
}
