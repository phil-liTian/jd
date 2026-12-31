using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    public class GetWineBlessCouponDetailRequest
    {
        public long MallID { get; set; }

        public string RoundNo { get; set; }

        public long UID { get; set; }
    }
}
