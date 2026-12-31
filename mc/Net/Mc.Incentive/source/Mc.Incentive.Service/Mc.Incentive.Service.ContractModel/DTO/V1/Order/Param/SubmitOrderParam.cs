using System.Collections.Generic;
using Mc.Mall.Enum;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Order
{
    /// <summary>
    /// 提交满赠订单传入参数
    /// </summary>
    public class SubmitOrderParam : BaseParam
    {
        /// <summary>
        /// 满赠基础信息主键ID
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 满赠详细信息主键ID
        /// </summary>
        public long IARID { get; set; }

        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 满赠高级规则发放数量（代表领取了几份满赠）
        /// </summary>
        public int SendIARCount { get; set; }

        /// <summary>
        /// 选择的小票ID集合
        /// </summary>
        public List<long> SmallTicketIDList { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource { get; set; }
        
        /// <summary>
        /// 验证参数（true：满足参数验证）
        /// </summary>
        /// <returns></returns>
        public override bool IsValid() => base.IsValid() && IARID > 0 && IBRID > 0 && UserID > 0;
    }
}