using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Order
{
    /// <summary>
    /// 一键补领 返回实体
    /// </summary>
    public class GetSendAllFailModel
    {
        /// <summary>
        /// 补赠是否全部成功
        /// </summary>
        public bool IsAllSuccess { get; set; }

        /// <summary>
        /// 补赠是否全部失败
        /// </summary>
        public bool IsAllFail { get; set; }

        /// <summary>
        /// 补赠结果描述
        /// </summary>
        public string Msg { get; set; }
    }

    public class GetSendAllFailResponse : LappResponse<GetSendAllFailModel> { }
}
