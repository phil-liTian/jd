using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public  class UpdateCategoryRankRequest:BaseIDRequest
    {
        /// <summary>
        /// 权重
        /// </summary>
        public int Rank;
    }
}
