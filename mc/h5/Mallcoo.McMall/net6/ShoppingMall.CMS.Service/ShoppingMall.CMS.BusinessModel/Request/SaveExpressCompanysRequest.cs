using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 保存快递公司
    /// </summary>
    public class SaveExpressCompanysRequest
    {
        public long ID { get; set; }
        public string CompanyName { get; set; }
        public string CompanyCode { get; set; }
        public string WxDeliveryID { get; set; }
        public string WxDeliveryName { get; set; }

        public bool IsAdd { get; set; }
    }
}
