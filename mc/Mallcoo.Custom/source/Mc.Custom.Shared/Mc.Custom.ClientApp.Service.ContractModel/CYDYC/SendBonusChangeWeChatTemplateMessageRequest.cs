using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CYDYC
{
    /// <summary>
    /// 定制-消费积分变动发送模板消息
    /// </summary>
    public class SendBonusChangeWeChatTemplateMessageRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        /// <summary>
        /// 会员卡面号
        /// </summary>
        public string CardNo { get; set; }
        public string WXOpenID { get; set; }
        /// <summary>
        /// 业务类型
        /// </summary>
        public string Biz { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 销售店铺号
        /// </summary>
        public string ShopNo { get; set; }
        /// <summary>
        /// 销售店铺名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 积分变动值
        /// </summary>
        public string Score { get; set; }
        /// <summary>
        /// 最新余额
        /// </summary>
        public string BalanceScore { get; set; }
        /// <summary>
        /// 变动时间
        /// </summary>
        public string Date { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},cardno:{CardNo}";
        }
    }
}
