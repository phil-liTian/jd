using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel
{
    /// <summary>
    /// 根据ID查询营销活动列表
    /// </summary>
    public class GetActivityListByIdsRequest 
    {
        /// <summary>
        /// 需要查询的ActivityID集合【必填】
        /// </summary>
        public List<long> ActivityIDs { get; set; }

        /// <summary>
        /// 是否展示团购列表
        /// </summary>
        public bool IsShowTuans { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GetActivityListByIdsRequest()
        {
            IsShowTuans = true;
        }
    }
}
