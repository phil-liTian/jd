using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [消费增加积分接口]参数
    /// </summary>
    public class PlusConsumeScoreParam : BaseParam
    {
        ///// <summary>
        ///// 应用ID
        ///// </summary>
        //public string AppID { get; set; }

        /// <summary>
        /// 事物ID（当前应用下不得重复，保证提交的唯一性）
        /// </summary>
        public string TransID { get; set; }

        /// <summary>
        /// 手机号（与卡号任其选一必填）
        /// </summary>
        public string MallCardNo { get; set; }
        public string Mobile { get; set; }
        public double Amount { get; set; }
        public DateTime TradeTime { get; set; }
        /// <summary>
        /// 该商户在猫酷系统中的唯一编号（与CrmShopID、DevShopID任其选一必填）
        /// </summary>
        public long? McShopID { get; set; }
        /// <summary>
        /// 该商户在商场CRM系统中的唯一编号（与ShopID、DevShopID任其选一必填）
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 该商户在本开发者中的唯一编号，若使用此编号，则需提前将商户对应编号导入猫酷系统（与ShopID、CrmShopID任其选一必填）
        /// </summary>
        public string DevShopID { get; set; }
        public string TradeSerialNo { get; set; } //可空
        public string PosID { get; set; }//可空

        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType? PayType;
        /// <summary>
        /// 消费交易单号
        /// </summary>
        public string TradeNO { get; set; }

        /// <summary>
        /// 积分渠道
        /// </summary>
        public ClientUser.Enum.ConsBonusOrigin BonusChannel { get; set; }
        /// <summary>
        /// 消费积分来源
        /// </summary>
        //public ConsBonusOrigin ConsBonusOrigin { get; set; } = ConsBonusOrigin.BigPos;

    }
}
