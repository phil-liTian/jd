using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.Tuan.API.ContractModel.Order
{
    /// <summary>
    /// 获取支付方式请求
    /// </summary>
    public class PayTypeRequest : RequestModel
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource datasource { get; set; }
    }
}
