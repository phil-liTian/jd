using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.DTO
{
    /// <summary>
    /// 创建商场工单返回信息
    /// </summary>
    [DataContract]
    public class MallApplyDTO
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallId { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }
    }
}
