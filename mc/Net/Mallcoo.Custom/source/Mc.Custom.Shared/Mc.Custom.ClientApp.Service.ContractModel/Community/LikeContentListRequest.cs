using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 我的点赞
    /// </summary>
    public class LikeContentListRequest : BaseMallIdRequest
    {

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 一页返回的数量
        /// </summary>
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// 最后一条数据的Id
        /// </summary>
        public long? LastDataId { get; set; }
    }
}
