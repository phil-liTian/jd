namespace Mc.Tuan.API.ContractModel
{
    /// <summary>
    /// 查询企业配置返回参数
    /// </summary>
    public class QueryEnterpriseConfigResponse
    {
        /// <summary>
        /// 配置Id
        /// </summary>
        public long BusinessConfigId { get; set; }
        /// <summary>
        /// 业务码
        /// </summary>
        public int BusinessCode { get; set; }
        /// <summary>
        /// 扩展信息
        /// </summary>
        public ChannelExtendInfo Extend { get; set; }
    }


    /// <summary>
    /// 渠道扩展信息
    /// </summary>
    public class ChannelExtendInfo {
        /// <summary>
        ///主标题
        /// </summary>
        public string MainTitle { get; set; }

        /// <summary>
        ///副标题
        /// </summary>
        public string SubTitle { get; set; }
    }
}
