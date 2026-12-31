using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 商户审核
    /// </summary>
    public class ShopAuditPassRequest:BaseMallIdRequest
    {
        /// <summary>
        /// 
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 修改人ID
        /// </summary>
        public virtual long UpdatorID { get; set; } = 0;

        /// <summary>
        /// 修改人
        /// </summary>
        public virtual string Updator { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"id:{ID}";
        }
    }
}
