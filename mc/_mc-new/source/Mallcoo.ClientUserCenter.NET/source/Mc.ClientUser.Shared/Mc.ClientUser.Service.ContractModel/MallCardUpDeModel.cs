using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    public class MallCardUpDeRequest : RequestModel
    {
        public long MallID { get; set; }

        public long UserID { get; set; }

        public DateTime ChangeDateTime { get; set; }
    }

    public class MallCardUpDeResponse : ResponseModel
    {

    }

    /// <summary>
    /// 用户消费And积分月度表重算Request
    /// </summary>
    public class UserCAndBMonthRecalculateRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime ConsumeDateTime { get; set; }
    }

    /// <summary>
    /// 用户消费And积分月度表重算Response
    /// </summary>
    public class UserCAndBMonthRecalculateResponse : ResponseModel
    {

    }

    /// <summary>
    /// 添加保级记录Request
    /// </summary>
    public class AddProtectionRecordRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }
}
