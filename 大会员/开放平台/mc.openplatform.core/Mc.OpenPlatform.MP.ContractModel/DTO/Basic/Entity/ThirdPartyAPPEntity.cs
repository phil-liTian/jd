using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// 第三方开发投放查询Model
    /// </summary>
    public class ThirdPartyAPPEntity
    {
        /// <summary>
        ///  应用ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        public string APPName { get; set; }

        /// <summary>
        /// 第三方开发者ID
        /// </summary>
        public long DevID { get; set; }

        /// <summary>
        /// 第三方名称
        /// </summary>
        public string DevName { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string ValidateString { get; set; }
    }
}
