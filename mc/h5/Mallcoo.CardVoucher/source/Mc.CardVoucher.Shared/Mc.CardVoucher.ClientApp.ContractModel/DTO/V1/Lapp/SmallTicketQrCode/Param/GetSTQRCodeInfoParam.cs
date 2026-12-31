using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.SmallTicketQrCode.Param
{
    /// <summary>
    /// 获取小票二维码详情展示的Request
    /// </summary>
    public class GetSTQRCodeInfoParam : LappBaseParam
    {
        /// <summary>
        /// 小票二维码详情ID
        /// </summary>
        public string ID { get; set; }
        public JumpType JumpType { get; set; }
    }
}
