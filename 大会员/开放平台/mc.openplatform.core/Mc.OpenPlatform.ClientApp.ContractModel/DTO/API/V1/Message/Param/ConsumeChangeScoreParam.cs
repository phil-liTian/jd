using Mallcoo.Lib.Enum;
using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message
{
    public class ConsumeChangeScoreParam : BaseParam
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime TradeTime { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }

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

        /// <summary>
        /// 当前积分
        /// </summary>
        public int CurScore { get; set; }

        /// <summary>
        /// 变动积分
        /// </summary>
        public int ChangeScore { get; set; }

        /// <summary>
        /// 变更备注
        /// </summary>
        public string ChangeRemark { get; set; }

    }
}
