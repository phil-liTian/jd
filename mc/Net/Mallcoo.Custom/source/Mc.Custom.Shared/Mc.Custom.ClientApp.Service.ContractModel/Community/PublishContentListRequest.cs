using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 我的发布
    /// </summary>
    public class PublishContentListRequest:BaseMallIdRequest
    {
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 一页返回的数量
        /// </summary>
        public int PageSize { get; set; }

    }
}
