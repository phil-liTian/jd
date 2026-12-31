using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel
{
    public class SPLBIRequest
    {
        public string Url { get; set; }
        public string Secret { get; set; }
        public long projectId { get; set; }
    }
    public class SPLBIProjectResponse<TData>
    {
        public int c { get; set; }
        public TData d { get; set; }
        public string e { get; set; }
    }

    public class SPLBIProjectNewTagGetUserListByUniqIDRequest : SPLBIRequest
    {
        public string category { get { return "user"; } }
        public string uniqueid { get; set; }
        public string type { get { return "export"; } }
    }
    public class SPLBIProjectTempCodeQuerySql : SPLBIRequest
    {
        /// <summary>
        /// 标签组合：[ [A,B],[C] ]代表满足“标签A或标签B”且“标签C”
        /// </summary>
        public IEnumerable<object> tags { get; set; }
    }

    public class SPLBIProjectGetUserTagsByMemberIDRequest : SPLBIRequest
    {
        public string memberId { get; set; }

        public string biAction { get; set; }
    }

    public class SPLBIProjectGetUserTagsByMemberIDRequestV2 : SPLBIProjectGetUserTagsByMemberIDRequest
    {
        public string OtherData { get; set; }
    }

    public class SPLBIProjectAddMemberTagsByMemberIDRequestV2 : SPLBIProjectGetUserTagsByMemberIDRequestV2
    {
        public string tagName { get; set; }
    }

    public class SPLBIProjectTempCodeQuerySqlResponse : SPLBIProjectResponse<SPLBIProjectTempCodeQuerySqlResponseDataModel>
    {

    }
    public class SPLBIProjectTempCodeQuerySqlResponseDataModel
    {
        public string tempCode { get; set; }
    }

    public class SPLBIProjectNewTagGetUserListByUniqIDRsponse : SPLBIProjectResponse<List<SPLBIProjectNewTagGetUserListByUniqIDRsponseDataModel>>
    {

    }

    public class SPLBIProjectNewTagGetUserListByUniqIDRsponseDataModel
    {
        public long? _uid { get; set; }
        public string _mobile { get; set; }
        public string _name { get; set; }
        public string _membercard_id { get; set; }
        public string _membercard { get; set; }
        public DateTime? _card_time { get; set; }
    }


    public class SPLBIProjectGetUserTagsByMemberIDRsponse : SPLBIProjectResponse<SPLBIProjectGetUserTagsByMemberIDRsponseDataModel>
    {

    }

    public class SPLBIProjectGetUserTagsByMemberIDRsponseDataModel
    {
        public int Code { get; set; }
        public List<SPLBIProjectGetUserTagsByMemberIDModel> Data { get; set; }
        public string Message { get; set; }
    }
    public class SPLBIProjectGetUserTagsByMemberIDModel
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Group { get; set; }
    }

    #region BI2.0
    public class SPLBIProjectGetUserTagsByMemberIDRsponseV2
    {
        public int code { get; set; }
        public List<SPLBIProjectGetUserTagsByMemberIDModelV2> data { get; set; }
        public string message { get; set; }
    }
    public class SPLBIProjectGetUserTagsByMemberIDModelV2
    {
        public string tag_category { get; set; }
        public string tag_name { get; set; }
        public string tag_group { get; set; }
    }

    public class SPLBIProjectGetMallTagsRsponseV2
    {
        public int Code { get; set; }
        public SPLBIProjectGetMallTagsModelV2 Data { get; set; }
        public string Message { get; set; }
    }

    public class SPLBIProjectGetMallTagsModelV2
    {
        public List<SPLBIGroupModel> customs { get; set; }
        public List<SPLBIGroupModel> defaults { get; set; }
        public List<SPLBIGroupModel> thirdParties { get; set; }
    }

    public class SPLBIGroupModel
    {
        public string group { get; set; }
        public List<SPLBICategoryModel> categories { get; set; }
    }

    public class SPLBICategoryModel
    {
        public string category { get; set; }
        public List<SPLBITagModel> tags { get; set; }
    }

    public class SPLBITagModel
    {
        public string group { get; set; }
        public string value { get; set; }
    }
    #endregion



}
