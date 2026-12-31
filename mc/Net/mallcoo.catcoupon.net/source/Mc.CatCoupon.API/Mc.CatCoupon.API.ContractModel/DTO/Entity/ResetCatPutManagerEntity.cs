using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    /// 发券失败之后修改猫管家的投放表,后面移走，TODO
    /// </summary>
    public class ResetCatPutManagerEntity
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 修改数量
        /// </summary>
        public int ResetCount { get; set; }

        /// <summary>
        /// 后台创建发券规则ID
        /// </summary>
        public long CatSendID { get; set; }
    }
}
