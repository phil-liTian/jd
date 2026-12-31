using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.HJ
{
    public class YJHJUnbindMallcard : LBaseMPEntity
    {
        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 荟聚会员卡号
        /// </summary>
        public string MallCardNo { get; set; }
        /// <summary>
        /// 宜家会员卡号
        /// </summary>
        public string YJCardNo { get; set; }
        /// <summary>
        /// 状态
        /// -1：未发送
        /// 0：未使用
        /// 1：已使用
        /// 2：发送失败
        /// </summary>
        public int Status { get; set; }

    }
}
