using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Job.Desensitization
{
    /// <summary>
    /// 脱敏字段
    /// </summary>
    public class DesensitizationModel
    {
        /// <summary>
        /// 姓名
        /// </summary>
        public bool IsSName { get; set; } = false;
        /// <summary>
        /// 身份证
        /// </summary>
        public bool IsSIdCardNumber { get; set; } = false;
        /// <summary>
        /// 手机号
        /// </summary>
        public bool IsSMobile { get; set; } = false;
        /// <summary>
        /// 地址
        /// </summary>
        public bool IsSHomeAddress { get; set; } = false;
        /// <summary>
        /// Email
        /// </summary>
        public bool IsSEmail { get; set; } = false;
        /// <summary>
        /// 车牌
        /// </summary>
        public bool IsSCarNumber { get; set; } = false;
        /// <summary>
        /// 昵称
        /// </summary>
        public bool IsNickName { get; set; } = false;

        public DesensitizationModel()
        {
            IsSName = false; IsSIdCardNumber = false; IsSMobile = false; IsSHomeAddress = false; IsSEmail = false; IsSCarNumber = false; IsNickName = false;
        }
    }
}
