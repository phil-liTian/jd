namespace Mc.Park.MP.WebSite.Model.BIService
{
    public class SPLBI
    {
    }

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

    public class SPLBIProjectGetUserTagsByMemberIDRequest : SPLBIRequest
    {
        public string memberId { get; set; }

        public string biAction { get; set; }
    }

    public class SPLBIProjectGetUserTagsByMemberIDRequestV2 : SPLBIProjectGetUserTagsByMemberIDRequest
    {
        public string OtherData { get; set; }
    }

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
}
