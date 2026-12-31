using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    public class GetConsumeAmonutSumRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 查询年，不填默认当前年
        /// </summary>
        public int? Year { get; set; }
    }
    public class GetConsumeAmonutSumResponse : ResponseModel<GetConsumeAmonutSumModel>
    {

    }

    public class GetConsumeAmonutSumModel
    { /// <summary>
      /// 消费金额总和
      /// </summary>
        public decimal ConsumeAmountSum { get; set; }
    }
}
