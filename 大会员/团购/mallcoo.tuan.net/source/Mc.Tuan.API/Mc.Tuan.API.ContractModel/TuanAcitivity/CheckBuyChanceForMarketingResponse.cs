using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.TuanAcitivity
{


    public class CheckBuyChanceForMarketingResponse : ResponseModel<CheckBuyChanceForMarketingModel>
    {

    }


    public class CheckBuyChanceForMarketingModel
    {
        /// <summary>
        /// 是否营销活动购买机会限购
        /// </summary>
        public bool IsBuyChanceLimit { get; set; }
    }
}
