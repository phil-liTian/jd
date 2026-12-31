using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    public class GetConsumeAmonutSumRequest : BaseRequest
    {
        /// <summary>
        /// 项目id
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long userId { get; set; }


        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }

        /// <summary>
        /// 查询的年，空或者0代表查询当前年
        /// </summary>
        public int? year { get; set; }

        public GetConsumeAmonutSumRequest()
        {

        }
    }
    public class GetConsumeAmonutSumDTO
    {
        /// <summary>
        /// 消费金额总和
        /// </summary>
        public decimal consumeAmountSum { get; set; }
    }
}
