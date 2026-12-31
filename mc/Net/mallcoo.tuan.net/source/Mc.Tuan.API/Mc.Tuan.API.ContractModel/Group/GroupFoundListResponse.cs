using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Group
{


    /// <summary>
    /// 拼单列表查询结果
    /// </summary>
    public class GroupFoundListResponse : ResponseModel<GroupFoundListModel>
    {

    }
    /// <summary>
    /// 团购列表查询结果
    /// </summary>
    public class GroupFoundListModel
    {
        /// <summary>
        /// 团购列表
        /// </summary>
        public List<GroupFoundDto> GroupOrders { get; set; }

        /// <summary>
        /// 服务器时间
        /// </summary>
        public long ServerTime { get; set; }

        /// <summary>
        /// 正在拼单人数
        /// </summary>
        public int  TotalOfferedNumber { get; set; }

    }
}
