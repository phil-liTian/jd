using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.MPPut
{
    /// <summary>
    /// 根据ID获取后台发券任务信息 出参
    /// </summary>
    public class GetmppicrByIDModel
    {
        /// <summary>
        /// 后台发券模板ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 异常数据数量
        /// </summary>
        public int ExceptionCount { get; set; }

        /// <summary>
        /// 投放失败的数量
        /// </summary>
        public int FailCount { get; set; }

        /// <summary>
        /// 投放成功的数量
        /// </summary>
        public int SuccessCount { get; set; }

        /// <summary>
        /// 投放状态
        /// </summary>
        public MPPutInState PutInState { get; set; }
    }
}
