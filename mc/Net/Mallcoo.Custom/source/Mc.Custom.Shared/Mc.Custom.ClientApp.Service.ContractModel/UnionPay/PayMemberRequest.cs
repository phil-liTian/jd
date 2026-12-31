using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.UnionPay
{
    public class PayMemberRequest: BusinessSourceModel
    {
        public PayMemberRequestMsgHead MsgHead { get; set; }
        public PayMemberRequestMsgBody MsgBody { get; set; }
        public MsgMac MsgMac { get; set; }
    }
    public class MsgMac
    {
        /// <summary>
        /// 签名
        /// </summary>
        public string Signature { get; set; }
    }

    /// <summary>
    /// 参数都为ASCII类型
    /// </summary>
    public class PayMemberRequestMsgHead
    {
        /// <summary>
        /// 版本号 001自增
        /// </summary>
        public string VersionID { get; set; }
        /// <summary>
        /// 字符编码 UTF-8
        /// </summary>
        public string CharSet { get; set; }
        /// <summary>
        /// 请求方系统代码
        /// </summary>
        public string OrgSenderID { get; set; }
        /// <summary>
        /// 接受方系统代码
        /// </summary>
        public string OrgReceiverID { get; set; }
        /// <summary>
        /// 交易类型 请求方交易时间,可选格式HHmmss
        /// </summary>
        public string TransType { get; set; }
        /// <summary>
        /// 交易代码
        /// </summary>
        public string TransID { get; set; }
        /// <summary>
        /// 交易名称
        /// </summary>
        public string TransName { get; set; }
        /// <summary>
        /// 请求方交易日期 请求方交易时间,可选格式HHmmss
        /// </summary>
        public string OrgSendDate { get; set; }
        /// <summary>
        /// 请求方交易时间 请求方交易时间,可选格式HHmmss
        /// </summary>
        public string OrgSendTime { get; set; }
        /// <summary>
        /// 请求方交易流水号 唯一标识一个报文,保证一天内唯一
        /// </summary>
        public string OrgSendTransID { get; set; }
        /// <summary>
        /// 接受方交易日期
        /// </summary>
        public string OrgRcvDate { get; set; }
        /// <summary>
        /// 接受方交易时间
        /// </summary>
        public string OrgRcvTime { get; set; }
        /// <summary>
        /// 接受方交易流水号 唯一标识一个报文,保证一天内唯一
        /// </summary>
        public string OrgRcvTransID { get; set; }
        /// <summary>
        /// 报文总记录数 如有多笔报文，填总数，无则填1
        /// </summary>
        public string MsgTotalNum { get; set; }
        /// <summary>
        /// 报文当前笔数 如有多笔报文，填当笔报文数，无则填1
        /// </summary>
        public string MsgNum { get; set; }
        /// <summary>
        /// 接收方处理结果码
        /// </summary>
        public string MsgRspCode { get; set; }
        /// <summary>
        /// 接收方处理结果说明
        /// </summary>
        public string MsgRspResult { get; set; }
        /// <summary>
        /// 交易方向 透传：1，非透传：0
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 透传标识 透传：1，非透传：0
        /// </summary>
        public string TransParentFlag { get; set; }
    }

    public class PayMemberRequestMsgBody
    {
        /// <summary>
        /// 领卡渠道  ALIPAY：支付宝，WECHAT：微信
        /// </summary>
        public string ChannelType { get; set; }
        /// <summary>
        /// 商户识别码
        /// </summary>
        public string MctCode { get; set; }
        /// <summary>
        /// 卡模板编码
        /// </summary>
        public string MbrSysCode { get; set; }
        /// <summary>
        /// 用户openId
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 用户授权
        /// </summary>
        public string AuthToken { get; set; }
        /// <summary>
        /// 卡模板Id
        /// </summary>
        public string CardId { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string UserMobile { get; set; }
        /// <summary>
        /// 用户性别
        /// </summary>
        public string UserSex { get; set; }
        /// <summary>
        /// 用户生日 如1988-01-01
        /// </summary>
        public string UserBirth { get; set; }
        /// <summary>
        /// 用户邮箱
        /// </summary>
        public string UserEmail { get; set; }
        /// <summary>
        /// 用户身份证号
        /// </summary>
        public string UserIdCard { get; set; }
        /// <summary>
        /// 详细地址
        /// </summary>
        public string UseAddre { get; set; }
        /// <summary>
        /// 城市
        /// </summary>
        public string UserCity { get; set; }
        /// <summary>
        /// 教育背景
        /// </summary>
        public string UserEducationBackgro { get; set; }
        /// <summary>
        /// 行业
        /// </summary>
        public string UserIndustry { get; set; }
        /// <summary>
        /// 收入
        /// </summary>
        public string UserIncome { get; set; }
        /// <summary>
        /// 兴趣爱好
        /// </summary>
        public string UserHabit { get; set; }
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string UserNickName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ThirdyPartyUrl { get; set; }

        public SortedDictionary<string, string> GetElementDic()
        {
            var elements = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var property in GetType().GetProperties())
            {
                //signDic.Add(property.Name, property.GetValue(request) + "");
                elements.Add(property.Name, (property.GetValue(this) ?? "null") + "");
            }
            return elements;
        }
    }


    #region 测试
    public class PayMemberResponse
    {
        ///// <summary>
        ///// 保持请求原文
        ///// </summary>
        //public PayMemberRequestMsgHead MsgHead { get; set; }
        public PayMemberResponseMsgBody MsgBody { get; set; }
        public MsgMac MsgMac { get; set; }


    }
    public class PayMemberResponseMsgBody
    {
        public string RetCode { get; set; } = "0000";
        public string MbrCardNo { get; set; }

        public SortedDictionary<string, string> GetElementDic()
        {
            var elements = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var property in GetType().GetProperties())
            {
                //signDic.Add(property.Name, property.GetValue(request) + "");
                elements.Add(property.Name, (property.GetValue(this) ?? "null") + "");
            }
            return elements;
        }
    }
    #endregion
}
