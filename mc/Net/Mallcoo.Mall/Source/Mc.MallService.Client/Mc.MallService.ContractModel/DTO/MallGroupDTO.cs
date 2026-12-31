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
    /// 集团信息
    /// </summary>
    [DataContract]
    public class MallGroupDTO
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
        /// 英文名称
        /// </summary>
        [DataMember(Name = "enName")]
        public string ENName { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [DataMember(Name = "address")]
        public string Address { get; set; }

        /// <summary>
        /// 所在城市
        /// </summary>
        [DataMember(Name = "city")]
        public string City { get; set; }

        /// <summary>
        /// 所在区县
        /// </summary>
        [DataMember(Name = "district")]
        public string District { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [DataMember(Name = "telphone")]
        public string Telphone { get; set; }

        /// <summary>
        /// LOGO
        /// </summary>
        [DataMember(Name = "logo")]
        public string Logo { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        [DataMember(Name = "desc")]
        public string Desc { get; set; }

        /// <summary>
        /// 项目类型(1:单项目  2:集团项目)
        /// </summary>
        [DataMember(Name = "projectType")]
        public int ProjectType { get; set; }

        /// <summary>
        /// 私有化CRM集团ID
        /// </summary>
        [DataMember(Name = "privateCRMGroupID")]
        public long PrivateCRMGroupID { get; set; }

        /// <summary>
        /// 集团商场（商场集团关系表）信息ID
        /// </summary>
        [DataMember(Name = "projectConfigID")]
        public long ProjectConfigID { get; set; }

        /// <summary>
        /// 删除|-1,冻结|0,正常|1
        /// </summary>
        [DataMember(Name = "status")]
        public Status Status { get; set; }


    }
}
