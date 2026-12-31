using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    public class BetaUserBindRequest : BaseMallIdRequest
    {
        /// <summary>
        /// 用户openid
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// faceid
        /// </summary>
        public string FaceID { get; set; }

        public override string verify()
        {
            if (string.IsNullOrEmpty(OpenID))
            {
                return "OpenID不能为空";
            }
            return base.verify();
        }
        public override string GetSearchKey()
        {
            return $"Mallid:{Mallid}，openid:{OpenID}";
        }
    }
}
