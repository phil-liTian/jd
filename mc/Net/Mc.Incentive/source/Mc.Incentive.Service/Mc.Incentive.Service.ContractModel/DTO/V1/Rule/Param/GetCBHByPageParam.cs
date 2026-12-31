namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 满赠领取页的小票列表传入参数实体
    /// </summary>
    public class GetCBHByPageParam : BaseParam
    {
        /// <summary>
        /// 满赠基础规则主键ID
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 满赠详细规则主键ID
        /// </summary>
        public long IARID { get; set; }

        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 每页显示数量
        /// </summary>
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// 当前查询页
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 纠正PageIndex参数，如果小于1则置为1
        /// </summary>
        /// <returns></returns>
        public GetCBHByPageParam CorrectPageIndex()
        {
            if (PageIndex < 1) PageIndex = 1;
            return this;
        }

        /// <summary>
        /// 验证参数（true：满足参数验证）
        /// </summary>
        /// <returns></returns>
        public override bool IsValid() => base.IsValid() && IBRID > 0 && UserID > 0 && IARID > 0 && PageIndex > 0 && PageSize > 0;

        /// <summary>
        /// 获取分页skip
        /// </summary>
        /// <returns></returns>
        public int GetPageSkip() => (PageIndex - 1) * PageSize;
    }
}