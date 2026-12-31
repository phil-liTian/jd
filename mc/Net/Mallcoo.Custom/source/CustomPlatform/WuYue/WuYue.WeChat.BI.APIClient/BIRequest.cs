using Raven.Rpc.IContractModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.BI.APIClient
{
    public class BIRequest
    {
        [JsonIgnore]
        public string Action { get; set; } = "query/GetBookmarkTemplateResult";
        public long ProjectId { get; set; }
        [JsonIgnore]
        public string APIKey { get; set; }
        public string APIId { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public List<BISelectedGroupsModel> SelectedGroups { get; set; }
        public BIConditionGroupModel ConditionGroup { get; set; }
        public List<BIFilterConditionModel> FilterConditions { get; set; }

        public BIRequest()
        {
            SelectedGroups = new List<BISelectedGroupsModel>() {
                new BISelectedGroupsModel()
                {
                    Category = 3,
                    Code = "eventTime",
                    Type = "date",
                    Value = "day"
                },
                //new BISelectedGroupsModel()
                //{
                //    Code = "mallname",
                //    Type = "string"
                //},
                //new BISelectedGroupsModel()
                //{
                //    Code = "park_name",
                //    Type=  "string"
                //}
            };
            ConditionGroup = new BIConditionGroupModel();
            FilterConditions = new List<BIFilterConditionModel>()
            {
                new BIFilterConditionModel(){
                    Code = "filter",
                    Conditions = new List<BIConditionModel>()
                }
            };
        }
    }

    public class BIPageRequest : BIRequest
    {
        public int PageSize { get; set; }
        public int PageNum { get; set; }
        //public override void loadForBIAPIRequest(BaseBIAPIRequest request)
        //{
        //    base.loadForBIAPIRequest(request);
        //    PageSize = request.PageSize;
        //    PageNum = request.PageIndex;
        //}
    }

    public class BISelectedGroupsModel
    {
        public long Category { get; set; }
        public string Code { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
    }

    public class BIConditionGroupModel
    {
        public List<BIConditionModel> Conditions { get; set; }
        public BIConditionGroupModel()
        {
            Conditions = new List<BIConditionModel>();
        }

    }

    public class BIConditionModel
    {
        public string Code { get; set; }
        public string Operator { get; set; }
        public IEnumerable<string> Values { get; set; }
    }

    public class BIFilterConditionModel
    {
        public string Code { get; set; }
        public List<BIConditionModel> Conditions { get; set; }
    }
}
