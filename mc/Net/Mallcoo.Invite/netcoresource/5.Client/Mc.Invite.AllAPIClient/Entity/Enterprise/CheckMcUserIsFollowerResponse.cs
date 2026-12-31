using System;
using System.Collections.Generic;

namespace Mc.Invite.AllAPIClient.Entity
{
    /// <summary>
    /// 根据猫酷用户ID和二维码配置ID取企微用户信息
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class CheckMcUserIsFollowerResponse : BusinessConfigBaseResponse
    {
        ///// <summary>
        ///// 业务状态码
        ///// </summary>
        //public int bizCode { get; set; }
        ///// <summary>
        /////  业务信息
        ///// </summary>
        //public string msg { get; set; }

        public CorpCustomerSimpleModel data { get; set; }

    }

    public class CorpCustomerSimpleModel
    {
        /// <summary>
        /// 服务商主体下的外部联系人UserID
        /// </summary>
        public string externalUserId { get; set; }
        /// <summary>
        /// 猫酷用户ID
        /// </summary>
        public long mcUserId { get; set; }

        /// <summary>
        /// 企微客户联系人ID
        /// </summary>
        public List<CorpFollowUserSimpleModel> followUsers { get; set; }
    }

    public class CorpFollowUserSimpleModel {
        /// <summary>
        /// 企微客户联系人ID
        /// </summary>
        public string userId { get; set; }

        /// <summary>
        /// 客户标签ID
        /// </summary>
        public List<string> tagIds { get; set; }

    }


    public class GetBusinessConfigResponse : BusinessConfigBaseResponse
    {
        public GetBusinessConfigModel data { get; set; }
    }

    public class GetBusinessConfigModel
    {
        public List<MyCorpUser> corpUserList { get; set; }
        public int mallId { get; set; }
        public string name { get; set; }
        public string weiXinQrCode { get; set; }
    }

    public class MyCorpUser
    {
        public string name { get; set; }
        public string qywxUserId { get; set; }
    }



}
