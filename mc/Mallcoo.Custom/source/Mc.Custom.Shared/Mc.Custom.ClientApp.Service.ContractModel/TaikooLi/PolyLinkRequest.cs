using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TaikooLi
{
    /// <summary>
    /// 获取保利游戏链接
    /// </summary>
    public class PolyLinkRequest:BaseMallIdRequest
    {
      /// <summary>
      /// 来源
      /// </summary>
        public string FromLink { get; set; }

        /// <summary>
        /// id
        /// </summary>
        public string Id { get; set; }
    }
}
