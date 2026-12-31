using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.GroupRule
{
    /// <summary>
    /// 判断指定集团券已发券数量是否超过限制
    /// </summary>
    public class IsJoinMallCanUpdateModel
    {
        /// <summary>
        /// 已发券数量
        /// </summary>
        public long SendCount { get; set; }

        /// <summary>
        /// 是否可以做变更
        /// </summary>
        public bool IsCanUpdate { get; set; }

        /// <summary>
        /// 券模板ID集合
        /// </summary>
        public List<long> CVRIDList { get; set; }
    }
}
