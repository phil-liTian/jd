using Mc.MallService.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.DTO
{
    /// <summary>
    /// 集团基础信息
    /// </summary>
    [DataContract]
    public class MallGroupSimDTO
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        [DataMember(Name = "id")]
        public long ID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 删除|-1,冻结|0,正常|1
        /// </summary>
        [DataMember(Name = "status")]
        public Status Status { get; set; }


    }
}
