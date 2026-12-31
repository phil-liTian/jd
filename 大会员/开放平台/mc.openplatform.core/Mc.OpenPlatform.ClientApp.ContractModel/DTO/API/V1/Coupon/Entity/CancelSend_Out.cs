using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 券作废（领取撤销）接口  返回的实体
    /// </summary>
    public class CancelSend_Out
    {
        /// <summary>
        /// 券码（操作成功的有值，不成功的无值）
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 操作是否成功（true：成功，false：失败）
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Code
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 提示信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CancelSend_Out()
        {
            IsSuccess = false;
        }
    }
}
