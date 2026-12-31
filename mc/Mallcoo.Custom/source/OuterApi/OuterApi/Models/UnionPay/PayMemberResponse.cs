using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq;
using System.Web;

namespace OuterApi.Models.UnionPay
{
    public class PayMemberResponse : UnionPayMemberNotice, IResponseModel<int>
    {
        ///// <summary>
        ///// 保持请求原文
        ///// </summary>
        //public PayMemberRequestMsgHead MsgHead { get; set; }
        public PayMemberResponseMsgBody MsgBody { get; set; }
        public MsgMac MsgMac { get; set; }
        [IgnoreDataMember]
        public int Code { get; set; }
        [IgnoreDataMember]
        public List<KeyValue<string, string>> Extension { get; set; }

        public string GetCode()
        {
            if (MsgBody.RetCode == "0000")
            {
                Code = 1;
            }
            return Code.ToString();
        }
    }
    public class PayMemberResponseMsgBody : MsgBody
    {
        public string RetCode { get; set; } = "0000";
        public string MbrCardNo { get; set; }
    }
}