using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Incentive
{
    /// <summary>
    /// 上传不可参与线上满赠的消费数据 入参
    /// </summary>
    public class UploadConsumeParam : BaseParam
    {
        /// <summary>
        /// 交易ID（唯一订单ID）（TradeNo）
        /// </summary>
        public string TransID { get; set; }

        /// <summary>
        /// 消费时间【必填】
        /// </summary>
        public DateTime TradeTime { get; set; }

        /// <summary>
        /// 消费金额【必填】
        /// </summary>
        public double TradeAmount { get; set; }

        /// <summary>
        /// pos机编号【选填】（根据商场判重需要进行填写）
        /// </summary>
        public string PosID { get; set; }

        /// <summary>
        /// 交易流水号【选填】（根据商场判重需要进行填写，弱于交易单号相同，则传相同的值）
        /// </summary>
        public string TradeSerialNo { get; set; }
        
        #region McShopID、CrmShopID、DevShopID任选其一
        /// <summary>
        /// 猫酷核销商户ID【选填】 【商户核销三选一】
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// CRM商户编号【选填】 【商户核销三选一】
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 开发者商户编号【选填】 【商户核销三选一】
        /// </summary>
        public string DevShopID { get; set; }
        #endregion
    }
}
