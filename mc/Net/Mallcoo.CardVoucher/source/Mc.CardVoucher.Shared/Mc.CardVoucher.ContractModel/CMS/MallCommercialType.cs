using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.CMS
{
    /// <summary>
    /// 商场业态
    /// </summary>
    public class MallCommercialType
    {
        /// <summary>
        /// 业态ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 父级ID (顶级则为0)
        /// </summary>
        public int ParentId { get; set; }

        /// <summary>
        /// 业态名称
        /// </summary>
        public string Name { get; set; }
    }
}
