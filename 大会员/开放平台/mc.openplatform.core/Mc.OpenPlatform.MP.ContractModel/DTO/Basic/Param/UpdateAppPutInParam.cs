using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// 修改应用投放信息
    /// </summary>
    public class UpdateAppPutInParam : BaseParam
    {
        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevID { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        public string APPID { get; set; }

        /// <summary>
        /// 投放信息集合
        /// </summary>
        public List<PutInInfo_App> PutInfoList { get; set; }
    }
}
