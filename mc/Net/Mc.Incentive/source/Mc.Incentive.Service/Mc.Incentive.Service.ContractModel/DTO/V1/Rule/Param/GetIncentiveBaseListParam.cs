namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 满赠活动列表的传入参数实体
    /// </summary>
    public sealed class GetIncentiveBaseListParam : BaseParam
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        
        /// <summary>
        /// 每页展示条数
        /// </summary>
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 数据类别（0：所有数据，1：即将开始，2：进行中，3：往期）
        /// </summary>
        public int IncentiveType { get; set; }

        /// <summary>
        /// 验证参数（true：满足参数验证）
        /// </summary>
        /// <returns></returns>
        public override bool IsValid() => base.IsValid() && PageSize > 0 && PageIndex > 0;

        /// <summary>
        /// 纠正PageIndex参数，如果小于1则置为1
        /// </summary>
        /// <returns></returns>
        public GetIncentiveBaseListParam CorrectPageIndex()
        {
            if (PageIndex < 1) PageIndex = 1;
            return this;
        }

        /// <summary>
        /// 获取分页skip
        /// </summary>
        /// <returns></returns>
        public int GetPageSkip() => (PageIndex - 1) * PageSize;
    }
}