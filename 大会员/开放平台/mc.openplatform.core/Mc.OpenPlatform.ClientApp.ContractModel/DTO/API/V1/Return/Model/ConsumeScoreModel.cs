using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Model
{
    /// <summary>
    /// 消费积分
    /// </summary>
    public class ConsumeScoreModel
    {
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 消费商户，该商户在猫酷系统中的唯一编号
        /// </summary>
        public long? McShopID { get; set; }

        /// <summary>
        /// 消费商户，该商户在商场CRM系统中的唯一编号
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// 消费积分
        /// </summary>
        public double Score { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 当前可退金额
        /// </summary>
        public double ReturnAmount { get; set; }

        /// <summary>
        /// 当前可退消费积分
        /// </summary>
        public double ReturnScore { get; set; }

    }
}
