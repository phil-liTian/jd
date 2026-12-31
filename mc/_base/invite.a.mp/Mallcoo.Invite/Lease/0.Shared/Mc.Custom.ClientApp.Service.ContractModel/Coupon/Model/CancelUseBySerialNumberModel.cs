using Mc.Custom.ClientApp.Service.ContractModel.Coupon.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Model
{
    /// <summary>
    /// 券撤销核销返回结果
    /// </summary>
    public class CancelUseBySerialNumberModel
    {
        //
        // 摘要:
        //     券码
        public string VCode { get; set; }

        //
        // 摘要:
        //     操作是否成功
        public bool IsSuccess { get; set; }
        //
        // 摘要:
        //     操作描述
        public string Msg { get; set; }

        //
        // 摘要:
        //     类型
        public int Code { get; set; }

    }

}
