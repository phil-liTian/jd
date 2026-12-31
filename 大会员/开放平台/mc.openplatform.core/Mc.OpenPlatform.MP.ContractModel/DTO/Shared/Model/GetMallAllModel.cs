using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Shared
{
    /// <summary>
    /// [获取所有商场接口]返回结果
    /// </summary>
    public class GetMallAllModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string Name { get; set; }

        public long? GroupID { get; set; }
    }
}
