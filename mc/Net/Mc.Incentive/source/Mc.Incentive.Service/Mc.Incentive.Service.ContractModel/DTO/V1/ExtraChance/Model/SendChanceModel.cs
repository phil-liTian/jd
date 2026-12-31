using Mc.Incentive.Service.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.ExtraChance
{
    /// <summary>
    /// 单次发放用户额外参与机会接口回参DTO
    /// </summary>
    public class SendChanceResponse : ResponseModel<SendChanceModel> { }

    /// <summary>
    /// 发放用户额外参与机会接口返回值Model
    /// </summary>
    public class SendChanceModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 渠道追踪ID（渠道内唯一）
        /// </summary>
        public string ChannelTraceID { get; set; }

        /// <summary>
        /// 结果Code
        /// </summary>
        public ServiceCode Code { get; set; }

        /// <summary>
        /// 结果描述
        /// </summary>
        public string CodeMsg { get; set; }

        /// <summary>
        /// 是否发放成功（true：成功，false：失败）
        /// 注：成功和重复提交数据都是true
        /// </summary>
        public bool Success { get; set; }
    }
}
