using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Group
{

    public class GroupDetailResponse : ResponseModel<GroupDetailModel>
    {

    }
    /// <summary>
    /// 团购列表查询结果
    /// </summary>
    public class GroupDetailModel
    {
        /// <summary>
        /// 拼团信息
        /// </summary>
        public GroupFoundDto GroupInfo { get; set; }

        /// <summary>
        /// 服务器时间
        /// </summary>
        public long ServerTime { get; set; }

    }
}
