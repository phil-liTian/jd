using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.TuanDetail
{
    public class CheckActivityLimitResponse : ResponseModel<CheckActivityLimitModel>
    {

    }

    public class CheckActivityLimitModel
    {
        /// <summary>
        /// 是否可以购买
        /// </summary>
        public bool IsCanBuy { get; set; }

    }
}
