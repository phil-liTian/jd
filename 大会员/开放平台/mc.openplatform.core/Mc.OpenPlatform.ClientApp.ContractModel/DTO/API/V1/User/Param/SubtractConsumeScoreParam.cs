using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [消费扣减积分接口]参数
    /// </summary>
    public class SubtractConsumeScoreParam : BaseParam
    {
        
        /// <summary>
        /// 事物ID（当前应用下不得重复，保证提交的唯一性）
        /// </summary>
        public string TransID { get; set; }


        /// <summary>
        /// 手机号（与卡号任其选一必填）
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 扣减积分
        /// </summary>
        public int Score { get; set; }

        /// <summary>
        /// 积分扣减时间
        /// </summary>
        public DateTime SubtractTime { get; set; }

        /// <summary>
        /// 积分扣减方（1：商场；2：商户）
        /// </summary>
        public int Deduction { get; set; }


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
        /// 积分原因
        /// </summary>
        public string Reason { get; set; }


        //public string TradeSerialNo { get; set; } //可空

        //public string PosID { get; set; }//可空

    }

    /// <summary>
    /// [查询积分是否扣减成功]参数
    /// </summary>
    public class SubtractConsumeScoreCheckParam : BaseParam
    {
        /// <summary>
        /// 事物ID（当前应用下不得重复，保证提交的唯一性）
        /// </summary>
        public string TransID { get; set; }
    }
}
