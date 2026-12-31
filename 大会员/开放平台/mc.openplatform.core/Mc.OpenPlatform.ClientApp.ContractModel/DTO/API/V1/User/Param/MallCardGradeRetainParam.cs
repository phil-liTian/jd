using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    public class MallCardGradeRetainParam
    {
        /// <summary>
        /// 第三方关联ID
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 当前会员卡Code
        /// </summary>
        public string CurCardCode { get; set; }

        /// <summary>
        /// 当前卡等级名称
        /// </summary>
        public string CurCardTitle { get; set; }
   
        /// <summary>
        /// 目标会员卡Code
        /// </summary>
        public string TargetCardCode { get; set; }

        /// <summary>
        /// 目标卡等级名称
        /// </summary>
        public string TargetCardTitle { get; set; }
 
        /// <summary>
        /// 保级时间
        /// </summary>
        public DateTime ExecutionTime { get; set; }
 
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 是否发送消息
        /// </summary>
        public bool IsMessageSwitch { get; set; }

        /// <summary>
        /// 发送时间（格式是：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public DateTime? SendTime { get; set; }
    }
}
