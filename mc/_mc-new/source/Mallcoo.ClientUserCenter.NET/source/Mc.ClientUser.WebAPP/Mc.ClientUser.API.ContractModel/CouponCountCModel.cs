using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class CouponCountCModel
    {
    }

    public class CouponCountRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 查询类别 1：可用券（与券包"可用券"列表一致）， 2：当前有效券（此时此刻该用户可以使用的券）， 3：历史券（不可用的券，已过期、已使用、已作废、已删除等）
        /// </summary>
        public int SearchType { get; set; }
        /// <summary>
        /// 券平台集合【选填，指定要显示哪些平台的券，如果不填，则表示全平台】
        /// </summary>
        public List<int> PlatformTypeList { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
}
