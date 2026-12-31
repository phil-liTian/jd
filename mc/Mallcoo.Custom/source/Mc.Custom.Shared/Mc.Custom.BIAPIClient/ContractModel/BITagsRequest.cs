using System.Collections.Generic;

namespace Mc.Custom.BIAPIClient.ContractModel
{
    public class BITagsRequest
    {
        public long MallID { get; set; }
        public long Uid { get; set; }
    }

    public class BITagsResponse
    {
        public int status { get; set; }
        public string msg { get; set; }
        public List<BITagsModel> tags { get; set; }
    }

    public class BITagsModel
    {
        public string tag_name { get; set; }
        public string tag_group { get; set; }
        public string tag_category { get; set; }
    }
}
