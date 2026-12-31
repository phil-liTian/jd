using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// 获取会员卡卡等级以及折扣率
    /// </summary>
    public class GetMemberCardInfoModel
    {
        /// <summary>
        /// 会员卡ID
        /// </summary>
        public long MallCardTypeID { get; set; }

        /// <summary>
        /// 会员卡编号
        /// </summary>
        public string CardCode { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string MallCardName { get; set; }

        /// <summary>
        /// 卡等级
        /// </summary>
        public int CardLevel { get; set; }

        /// <summary>
        /// 折扣
        /// </summary>
        public float CardDiscount { get; set; }
                
    }
}
