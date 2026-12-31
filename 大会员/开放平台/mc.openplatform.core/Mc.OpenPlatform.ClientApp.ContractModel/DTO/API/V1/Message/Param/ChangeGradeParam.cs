using Mallcoo.Lib.Enum;
using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message
{
    public class ChangeGradeParam : BaseParam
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
        /// 当前等级
        /// </summary>
        public string CurrentGrade { get; set; }

        /// <summary>
        /// 原先等级
        /// </summary>
        public string OriginalGrade { get; set; }

        /// <summary>
        /// 变时间
        /// </summary>
        public DateTime ChangeTime { get; set; }

    }
}
