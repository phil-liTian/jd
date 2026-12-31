using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Param
{
    public class GetOpenUserByCreateParam : BaseParam
    {
        /// <summary>
        /// 商场ID（必传）
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID（必传）
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 第三方系统类型ID（必传）
        /// </summary>
        public string TPSTID { get; set; }
    }
}
