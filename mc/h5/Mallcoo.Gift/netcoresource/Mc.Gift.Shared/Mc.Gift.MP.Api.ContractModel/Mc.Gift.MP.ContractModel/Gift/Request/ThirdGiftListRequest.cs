using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public  class ThirdGiftListRequest:BaseMallIDRequest
    {
        /// <summary>
        /// 礼品名称
        /// </summary>
         public string Name { get; set; }
        /// <summary>
        /// 条数
        /// </summary>
         public int Limit { get; set; }
    }
}
