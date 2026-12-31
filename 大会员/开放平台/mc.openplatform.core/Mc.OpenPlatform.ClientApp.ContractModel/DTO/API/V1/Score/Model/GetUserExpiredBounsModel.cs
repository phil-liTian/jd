using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Score.Model
{
    public class GetUserExpiredBounsModel
    {
        /// <summary>
        /// 积分清零积分 
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 积分到期时间（清零时间）
        /// </summary>
        public DateTime ClearTime { get; set; }

    }
}
