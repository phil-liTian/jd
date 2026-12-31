using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 资金提现接口
    /// </summary>
    public class FundWithdrawRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 店铺Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 提现金额
        /// </summary>
        public decimal WithdrawAmount { get; set; }

        /// <summary>
        /// 必须要传的支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 银行提现附言
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 随机传入的数字，防止页面重提交提现数据
        /// </summary>
        public string BusinessNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return ShopId.ToString() + "|" + BusinessNo;
        }
    }
}
