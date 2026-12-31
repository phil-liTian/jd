using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Model
{
    /// <summary>
    /// 执行退货
    /// </summary>
    public class ConsumeOrderExecuteModel
    {
        /// <summary>
        /// 猫酷退货ID
        /// </summary>
        //public long McReturnID;

        /// <summary>
        /// 扣除消费积分值
        /// </summary>
        public double ReturnScore;

        /// <summary>
        /// 消费积分差值
        /// </summary>
        public double DifferentScore;

    }
}
