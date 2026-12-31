using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel.MallGroup
{
    /// <summary>
    /// 商场基础信息
    /// </summary>
    public class MallSimpleModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场名称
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
        /// 商场LOGO
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        /// 所在城市
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 私有化CRM商场ID
        /// </summary>
        public long PrivateCRMMallID { get; set; }
        /// <summary>
        /// 商场主数据ID
        /// </summary>
        public long MainID { get; set; }
    }
}
