
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Lottery
{
    public class GetUserChanceParam : BaseParam
    {
        /// <summary>
        /// 抽奖ID
        /// </summary>
        public long BiID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }


    }


}
