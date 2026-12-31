using Mc.Custom.ClientApp.Service.ContractModel.BI;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Util
{
    public class BaseBIRequest : RequestModel
    {
        [JsonIgnore]
        public string Action { get; set; } = "query/GetBookmarkTemplateResult";
        public long ProjectId { get; set; }
        [JsonIgnore]
        public string APIKey { get; set; }
        [JsonIgnore]
        public string APIType { get; set; }
        public string APIId { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public List<BISelectedGroupsModel> SelectedGroups { get; set; }
        public BIConditionGroupModel ConditionGroup { get; set; }
        public List<BIFilterConditionModel> FilterConditions { get; set; }
        public bool HasBIWebData { get; set; } = false;
        public string ContrastType { get; set; } = "nocontrast";
        public BaseBIRequest()
        {
            SelectedGroups = new List<BISelectedGroupsModel>();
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
    public class BIRequest : BaseBIRequest
    {
        /// <summary>
        /// BI请求基类， 默认包含一个按时间类型分组的SelectedGroup，日周月
        /// </summary>
        public BIRequest()
        {
            SelectedGroups = new List<BISelectedGroupsModel>()
            {
                //new BISelectedGroupsModel()
                //{
                //    Category = 3,
                //    Code = "eventTime",
                //    Type = "date",
                //    Value = "day"
                //},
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
        public void loadForBIAPIRequest(BaseBIAPIRequest request)
        {
            APIKey = request.Action;
            StartDate = request.StartDate;
            EndDate = request.EndDate;
            if (SelectedGroups != null && !string.IsNullOrWhiteSpace(request.DateType))
            {
                SelectedGroups[0].Value = request.DateType;
            }
            ////商场
            //if (request.MallIDs != null && request.MallIDs.Count > 0)
            //{
            //    FilterConditions[0].Conditions.Add(new BIConditionModel()
            //    {
            //        Code = "mallid",
            //        Operator = "in",
            //        Values = request.MallIDs.Select(o => o + "")
            //    });
            //}
        }

        public void AddCondition(BIConditionModel biConditionModel)
        {
            ConditionGroup.Conditions.Add(biConditionModel);
        }

        public void AddFilter(BIConditionModel biConditionModel)
        {
            FilterConditions[0].Conditions.Add(biConditionModel);
        }
    }

    public class BISelectedGroupsModel
    {
        public long? Category { get; set; }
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
        /// <summary>
        /// in(包含),contains(包含 模糊搜索),equals(等于)
        /// </summary>
        public string Operator { get; set; }
        public string Type { get; set; }
        public IEnumerable<string> Values { get; set; }
    }

    public class BIFilterConditionModel
    {
        public string Code { get; set; }
        public List<BIConditionModel> Conditions { get; set; }
    }

    public class BIEventRequest : BaseBIRequest
    {
        public BIEventRequest() : base()
        {
            APIType = "Event";
            Action = "query/GetBookmarkEventResult";
        }
    }
    public class BITemplateRequest : BaseBIRequest
    {
        public BITemplateRequest() : base()
        {
            APIType = "Template";
            Action = "query/GetBookmarkTemplateResult";
        }
    }
    public class BIAttributeRequest : BaseBIRequest
    {
        public BIAttributeRequest() : base()
        {
            APIType = "Attribute";
            Action = "query/GetBookmarkAttributeResult";
        }
    }


    public class BIGetConsumeRecordsRequest : RequestModel
    {
        public long ProjectId { get; set; }
        /// <summary>
        /// yyyy-MM-dd
        /// </summary>
        public string EventBeginTime { get; set; }
        /// <summary>
        /// yyyy-MM-dd
        /// </summary>
        public string EventEndTime { get; set; }
        public int PageSize { get; set; } = 100;
        public int PageNum { get; set; } = 1;
    }

    public class BIGetCouponDerivedRequest : BaseBIRequest
    {
        public long MallID { get; set; }
        public long PlanID { get; set; }
    }
}
