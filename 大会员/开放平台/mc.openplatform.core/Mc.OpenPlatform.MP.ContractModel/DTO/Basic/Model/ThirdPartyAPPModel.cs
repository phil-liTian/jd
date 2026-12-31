using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// 第三方开发投放查询列表
    /// </summary>
    public class ThirdPartyAPPListModel
    {
        /// <summary>
        /// 应用列表
        /// </summary>
        public List<ThirdPartyAPPEntity> ThirdPartyAPP { get; set; }


        /// <summary>
        /// 初始化
        /// </summary>
        public ThirdPartyAPPListModel()
        {
            ThirdPartyAPP = new List<ThirdPartyAPPEntity>();
        }
    }
}
