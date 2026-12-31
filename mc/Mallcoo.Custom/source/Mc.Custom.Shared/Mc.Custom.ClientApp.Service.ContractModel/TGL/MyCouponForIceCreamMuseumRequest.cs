using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    /// <summary>
    /// 获取券包里面含有冰激凌相关活动的券
    /// </summary>
    public class MyCouponForIceCreamMuseumRequest : BaseMallIdRequest
    {
        /// <summary>
        ///   当前页最小ID【必填】[因为是倒序](首页则填写0)
        /// </summary>
        public int MinID { get; set; }
       /// <summary>
       /// 一页几条数据
       /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        ///查询类别【选填】 1：可用券（与券包"可用券"列表一致）， 2：当前有效券（此时此刻该用户可以使用的券）， 3：历史券（不可用的券，已过期、已使用、已作废、已删除等），
        /// 注：若此类别有值，则所有选填的查询条件，全部基于此类别下做查询
        /// </summary>
        public int SearchType { get; set; }
    }
}
