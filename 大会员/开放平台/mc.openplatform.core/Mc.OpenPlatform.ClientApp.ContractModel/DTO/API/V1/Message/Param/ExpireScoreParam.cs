using Mallcoo.Lib.Enum;
using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message
{
    public class ExpireScoreParam : BaseParam
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string MallCardNo { get; set; }
        /// <summary>
        /// 过期时间当天将要过期的积分总值
        /// </summary>
        public int CurExpireScore { get; set; }
        /// <summary>
        /// 在过期时间前要过期的总积分
        /// </summary>
        public int TotalExpireScore { get; set; }
        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 消息发送时间
        /// </summary>
        public DateTime? SendTime { get; set; }

    }
}
