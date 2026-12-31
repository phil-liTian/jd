using Mc.Tuan.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.Tuan.API.ContractModel
{
    /// <summary>
    /// 查询企微配置参数
    /// </summary>
    public class QueryEnterpriseConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场编号
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 团购编号
        /// </summary>
        public long TuanId { get; set; }

        /// <summary>
        ///页面位置
        /// </summary>
        public PageLocationType PageLocation { get; set; }

        /// <summary>
        ///渠道，微信传1
        /// </summary>
        public EnterpriseChannel Channel { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public int? DataSource { get; set; }
    }
}
