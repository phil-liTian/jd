using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    public class GetWineBlessDetailRequest : PageBase
    {
        public long MallID { get; set; }

        public string RoundNo { get; set; }

        public long UID { get; set; }

        /// <summary>
        /// 列表类型。1：发出记录，2：收下记录
        /// </summary>
        public int Type { get; set; }
    }
}
