
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Lottery
{
    public class AddChanceParam : BaseParam
    {
        /// <summary>
        /// 抽奖ID
        /// </summary>
        public long BiID { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 需增加的机会数量
        /// </summary>
        public int Count { get; set; }


        /// <summary>
        /// 初始化
        /// </summary>
        public AddChanceParam()
        {
        }
    }


}
