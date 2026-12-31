using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Consume
{
    /// <summary>
    /// 查询消费单是否在线上、线下已参与满赠 入参
    /// </summary>
    public class GetForRelationParam : BaseParam
    {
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

        /// <summary>
        /// 商户ID【与ShopCode二选一】
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户编号【与ShopID二选一】
        /// </summary>
        public string ShopCode { get; set; }
    }
}
