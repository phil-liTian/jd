using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API
{
    /// <summary>
    /// 基础分页参数
    /// </summary>
    public class BasePageParam : BaseParam
    {
        /// <summary>
        /// 默认数量
        /// </summary>
        public int PageSize { get; set; } = 10;
        /// <summary>
        /// 默认页码
        /// </summary>
        public int PageIndex { get; set; } = 1;

    }
}