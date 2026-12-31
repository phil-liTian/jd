using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo
{
    /// <summary>
    /// 猫管家券核销列表导出参数
    /// </summary>
    public class UseDetailExportParam
    {
        //
        // 摘要:
        //     商场ID
        public long MallID { get; set; }
        //
        // 摘要:
        //     商户ID
        public long ShopID { get; set; }
        //
        // 摘要:
        //     核销时间开始
        public DateTime? OperatorTimeBegin { get; set; }
        //
        // 摘要:
        //     核销时间结束
        public DateTime? OperatorTimeEnd { get; set; }
        //
        // 摘要:
        //     核销方（非外部传入）
        public VerificationType Verification { get; set; }
        //
        // 摘要:
        //     发送邮件
        public string Email { get; set; }
    }
}
