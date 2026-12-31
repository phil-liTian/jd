using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    /// <summary>
    /// 更新绑定会员信息
    /// </summary>
    public class UpdateBetaUserInfoRequest : BaseMallIdRequest
    {
        /// <summary>
        /// uid
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 性别  0:未知  1:男  2:女
        /// </summary>
        public int Gender { get; set; }

        /// <summary>
        /// 身高(单位：厘米)范围：50~260
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// 体重 单位：公斤，范围：5~220
        /// </summary>
        public int Weight { get; set; }

        /// <summary>
        /// 年龄 范围：1~99
        /// </summary>
        public int Age { get; set; }


        public override string GetSearchKey()
        {
            return $"Mallid:{Mallid}，uid:{UserID}";
        }
    }
}

