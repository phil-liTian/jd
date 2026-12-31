using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.DTO
{
    /// <summary>
    /// 商场业态信息
    /// </summary>
    [DataContract]
    public class MallCategoryBriDTO
    {
        /// <summary>
        /// 编号
        /// </summary>
        [DataMember(Name = "code")]
        public int Code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        [DataMember(Name = "icon")]
        public string Icon { get; set; }
    }
}
