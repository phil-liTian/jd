using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Shared
{
    /// <summary>
    /// 集团信息
    /// </summary>
    public class MallGroupModel
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 集团名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 集团商场（商场集团关系表）信息ID
        /// </summary>
        public long ProjectConfigID { get; set; }
    }
}
