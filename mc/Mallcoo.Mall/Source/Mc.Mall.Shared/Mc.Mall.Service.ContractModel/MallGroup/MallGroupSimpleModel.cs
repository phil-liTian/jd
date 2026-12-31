using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel.MallGroup
{
    /// <summary>
    /// 集团基础信息
    /// </summary>
    public class MallGroupSimpleModel
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 组织名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 英文名称
        /// </summary>
        public string ENName { get; set; }
        /// <summary>
        /// 联系电话
        /// </summary>
        public string Telphone { get; set; }
        /// <summary>
        /// 所在城市
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// LOGO
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        /// 集团商场（商场集团关系表）信息ID
        /// </summary>
        public long ProjectConfigID { get; set; }
        /// <summary>
        /// 私有化CRM集团ID
        /// </summary>
        public long PrivateCRMGroupID { get; set; }
    }
}
