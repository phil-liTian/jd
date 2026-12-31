using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class GetSTQRCodeInfoModel
    {

        /// <summary>
        /// 小票二维码ID（明细，SmallTicketQrCodeInfo表）
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 小票二维码ID（规则，SmallTicketQrCode表）
        /// </summary>
        public long SmallTicketQrCodeID { get; set; }

        /// <summary>
        /// 场景名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 跳转类型
        /// </summary>
        public JumpType JumpType { get; set; }

        /// <summary>
        /// 跳转链接[对应跳转类型：外部链接]
        /// </summary>
        public string JumpLink { get; set; }

        /// <summary>
        /// 积分[对应跳转类型：积分领取页面]
        /// </summary>
        public int Points { get; set; }

        /// <summary>
        /// 每人最多领取OR每人抽奖次数
        /// </summary>
        public int EPCount { get; set; }

        /// <summary>
        /// 第三方ID【券ID、优惠ID、抽奖ID...】
        /// </summary>
        public string ThirdPartyID { get; set; }

        public int ThirdPartyTypeID { get; set; }

        public string ThirdPartyUrl { get; set; }
    }

}
