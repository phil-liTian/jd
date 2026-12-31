using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 参与街区
    /// </summary>
    public class JoinStreetEntity
    {
        /// <summary>
        ///商场ID(SP_Mall.Mall._id)
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商场名称(SP_Mall.Mall.Name)
        /// </summary>
        public string Name { get; set; }
    }
}
