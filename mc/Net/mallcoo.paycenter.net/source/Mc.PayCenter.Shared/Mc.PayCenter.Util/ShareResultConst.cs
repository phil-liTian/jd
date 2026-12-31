using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Util
{
    public class ShareResultConst
    {
        public static Dictionary<string, ShareResultEntityConst> shareResultDict = null;

        static ShareResultConst()
        {
            shareResultDict = new Dictionary<string, ShareResultEntityConst>();
            shareResultDict.Add("NO_RELATION", new ShareResultEntityConst()
            {
                Type = 1,
                ErrMsg = "分账关系已解除 需绑定分账接收方"
            });
            shareResultDict.Add("RECEIVER_HIGH_RISK",

                new ShareResultEntityConst()
                {
                    Type = 1,
                    ErrMsg = "高风险接收方,建议更换接收方"
                }
                );
            shareResultDict.Add("NO_AUTH",
                 new ShareResultEntityConst()
                 {
                     Type = 1,
                     ErrMsg = "分账权限已解除"
                 }
                );
            shareResultDict.Add("PAYER_ACCOUNT_ABNORMAL",
                 new ShareResultEntityConst()
                 {
                     Type = 1,
                     ErrMsg = "分出方账户异常"
                 });
            shareResultDict.Add("INVALID_REQUEST",
                 new ShareResultEntityConst()
                 {
                     Type = 1,
                     ErrMsg = "描述参数设置失败"
                 });

            shareResultDict.Add("PARAM_ERROR",
                   new ShareResultEntityConst()
                   {
                       Type = 1,
                       ErrMsg = ""
                   });
            shareResultDict.Add("ACCOUNT_ABNORMAL",
                 new ShareResultEntityConst()
                 {
                     Type = 2,
                     ErrMsg = "分账接收账户异常,请商户登录微信后台确认账户状态"
                 });
            shareResultDict.Add("RECEIVER_REAL_NAME_NOT_VERIFIED",
                 new ShareResultEntityConst()
                 {
                     Type = 2,
                     ErrMsg = "接收方微信未实名"
                 });
            shareResultDict.Add("RECEIVER_RECEIPT_LIMIT ",
                 new ShareResultEntityConst()
                 {
                     Type = 2,
                     ErrMsg = "接收方已达收款限额"
                 });
        }
    }
    /// <summary>
    /// 分账结果说明
    /// </summary>
    public class ShareResultEntityConst
    {
        /// <summary>
        /// 类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 错误描述
        /// </summary>
        public string ErrMsg { get; set; }
    }
}
