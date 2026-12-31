namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
{
    /// <summary>
    /// 获取可用券规则入参[参数]
    /// </summary>
    public class GetRulesParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券规则名称（标题）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券规则编号(各券模块自己的编号)
        /// </summary>
        public string PlatformRuleNo { get; set; }

        /// <summary>
        /// 是否仅获取有效可用的数据
        /// </summary>
        public bool IsOnlyValidData { get; set; }

        /// <summary>
        /// 每页数量，默认为10
        /// </summary>
        public int pageSize { get; set; }

        /// <summary>
        /// 分页 页码，默认为1
        /// </summary>
        public int pageIndex { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public GetRulesParam()
        {
            pageSize = 10;
            pageIndex = 1;
        }
    }
}
