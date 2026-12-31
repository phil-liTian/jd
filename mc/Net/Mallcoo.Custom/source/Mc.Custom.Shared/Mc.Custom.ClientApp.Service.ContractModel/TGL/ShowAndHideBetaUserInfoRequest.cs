using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    public class ShowAndHideBetaUserInfoRequest : BaseMallIdRequest
    {
        /// <summary>
        /// uid
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// isHide
        /// </summary>
        public bool IsHide { get; set; }

        public override string GetSearchKey()
        {
            return $"Mallid:{Mallid}，uid:{UserID}";
        }
    }
}
