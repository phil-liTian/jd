using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg
{
    /// <summary>
    /// 申请单环节变更消息Model
    /// </summary>
    public class RequestNoteStepChangeModel
    {
        public bool ExpectationChanged { get; set; }

        public string ThirdApplyId { get; set; }

        /// <summary>
        /// 环节通过情况 10, “全部通过” 20, “部分通过” 30, “没有通过”
        /// applyStep为20或40的时候stepPassType有值
        /// </summary>
        public int StepPassType { get; set; }

        public bool IsOffline { get; set; }

        /// <summary>
        /// 10:申请 20:审核 30:收货 40:处理 50:待用户确认 60:完成 70:取消
        /// </summary>
        public int ApplyStep { get; set; }

        public string ContractNumber { get; set; }

        public string OrderId { get; set; }
    }
}
