using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TaikooLi
{
    /// <summary>
    /// 打标签
    /// </summary>
    public class TaikooLiAddMemberTagRequest : BaseMallIdUIDRequest
    {
      /// <summary>
      /// 标签名称
      /// </summary>
        public string TagName { get; set; }

    }
}
