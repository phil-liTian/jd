using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 进件提交结果集
    /// </summary>
    public class SubmitApplyMentOrderRspResult
    {
        /// <summary>
        /// 渠道结果
        /// </summary>
        public string ChannelResult { get; set; }
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        ///结果消息
        /// </summary>
        public string Message { get; set; }
    }
    /// <summary>
    /// 京东进件提交结果
    /// </summary>
    public class JdaSubmitApplyMentOrderRspModel
    {
        /// <summary>
        /// 是否更新
        /// </summary>
        public bool IsModify { get; set; }
        /// <summary>
        /// 店铺编号
        /// </summary>
        public string ShopNum { get; set; }

        /// <summary>
        /// 代理商编号
        /// </summary>
        public string AgentNum { get; set; }
        /// <summary>
        /// 商户编号
        /// </summary>
        public string CustomerNum { get; set; }
        /// <summary>
        /// 结算编号
        /// </summary>
        public string SettleNum { get; set; }

        /// <summary>
        /// 附件更新记录
        /// </summary>
        public List<AttachUpdateRecord> AttachRecords { get; set; }
    }

    /// <summary>
    /// 附件更新记录
    /// </summary>
    public class AttachUpdateRecord
    {
        /// <summary>
        /// 附件Id
        /// </summary>
        public string AttachId { get; set; }
        /// <summary>
        /// 附件编号
        /// </summary>
        public string AttachNum { get; set; }

        /// <summary>
        /// 京东附件地址
        /// </summary>
        public string JdAUrl { get; set; }

    }
}
