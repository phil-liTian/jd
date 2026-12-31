using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Param
{
    /// <summary>
    /// 开发者获取Ticket参数
    /// </summary>
    public class GetTicketByDevIDParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevID { get; set; }
    }
}
