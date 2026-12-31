using Mc.DataAccess.Model.MallTags;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Model
{
    /// <summary>
    /// 项目标签
    /// </summary>
    public class SegmentModel
    {
        /// <summary>
        /// 标签名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 标签人数
        /// </summary>
        public long ExecuteCount { get; set; }

    }

}
