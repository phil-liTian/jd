using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MQ
{
    /// <summary>
    /// 会员保级成功事件
    /// </summary>
    public class MQGradeRetainRequest : MQBaseRequest<MQGradeRetainNotifyModel>
    {

    }
    /// <summary>
    /// 会员保级成功事件
    /// </summary>
    public class MQGradeRetainNotifyModel : IMQMessageModel
    {
        /// <summary>
        /// 事件ID
        /// </summary>
        public string EventID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 外部编号
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 当前卡等级ID
        /// </summary>
        public long CurCardID { get; set; }
        /// <summary>
        /// 当前卡等级名称
        /// </summary>
        public string CurCardTitle { get; set; }
        /// <summary>
        /// 目标卡等级ID
        /// </summary>
        public long TargetCardID { get; set; }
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
        public long GetMallID()
        {
            return MallID;
        }

        public long GetUID()
        {
            return UserID;
        }
    }
}
