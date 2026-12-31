using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PromotionMPl.ViewModel
{
    public class GetRightsSetRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetRightsSetResponse : ResponseModel<List<RightsSetParam>> { }
}
