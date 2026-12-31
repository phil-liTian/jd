namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 该满赠对应的规则列表的传入实体
    /// </summary>
    public class GetIARListByIBRIDParam : BaseParam
    {
        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 满赠基础规则ID
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 满足条件的金额（没有为0）
        /// </summary>
        public double ConsumeMoney { get; set; }

        /// <summary>
        /// 满足条件的积分（没有为0）
        /// </summary>
        public double ConsumeScore { get; set; }

        /// <summary>
        /// 满足条件的消费笔数（没有为0）
        /// </summary>
        public int ConsumeNumber { get; set; }

        /// <summary>
        /// 每页展示条数
        /// </summary>
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 纠正PageIndex参数，如果小于1则置为1
        /// </summary>
        /// <returns></returns>
        public GetIARListByIBRIDParam CorrectPageIndex()
        {
            if (PageIndex < 1) PageIndex = 1;
            return this;
        }
        
        /// <summary>
        /// 验证参数（true：满足参数验证）
        /// </summary>
        /// <returns></returns>
        public override bool IsValid() => base.IsValid() && IBRID > 0 && PageIndex > 0 && PageSize > 0;
        
        /// <summary>
        /// 获取分页skip
        /// </summary>
        /// <returns></returns>
        public int GetPageSkip() => (PageIndex - 1) * PageSize;
    }
}