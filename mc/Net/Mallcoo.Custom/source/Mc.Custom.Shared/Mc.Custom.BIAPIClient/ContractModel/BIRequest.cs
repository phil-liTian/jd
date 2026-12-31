using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel
{
    #region BI1.0
    public class BaseBIRequest : RequestModel
    {
        [JsonIgnore]
        public string Url { get; set; }
        [JsonIgnore]
        public string APPID { get; set; }
        [JsonIgnore]
        public string BISecret { get; set; }
        [JsonIgnore]
        public string BIIV { get; set; }
        [JsonIgnore]
        public string Action { get; set; } = "query/GetBookmarkTemplateResult";
        public long ProjectId { get; set; }
        [JsonIgnore]
        public string APIKey { get; set; }
        [JsonIgnore]
        public string APIType { get; set; }
        public string APIId { get; set; }
        public string StartDate
        {
            get { return StartDateTime.ToString("yyyy-MM-dd"); }
            set
            {
                if (DateTime.TryParse(value, out DateTime _time))
                {
                    StartDateTime = _time;
                }
            }
        }
        public DateTime StartDateTime { get; set; }
        public string EndDate
        {
            get { return EndDateTime.ToString("yyyy-MM-dd"); }
            set
            {
                if (DateTime.TryParse(value, out DateTime _time))
                {
                    EndDateTime = _time;
                }
            }
        }
        public DateTime EndDateTime { get; set; }
        public List<BISelectedGroupsModel> SelectedGroups { get; set; }
        public BIConditionGroupModel ConditionGroup { get; set; }
        public List<BIFilterConditionModel> FilterConditions { get; set; }
        public bool HasBIWebData { get; set; } = false;
        public string ContrastType { get; set; } = "nocontrast";
        [JsonIgnore]
        public long MallID { get; set; }
        /// <summary>
        /// BI版本
        /// </summary>
        public int Version { get; set; }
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

        public void AddCondition(BIConditionModel biConditionModel)
        {
            if (!string.IsNullOrEmpty(biConditionModel.Code))
            {
                ConditionGroup.Conditions.Add(biConditionModel);
            }
        }
        public void AddConditions(IEnumerable<BIConditionModel> biConditionModels)
        {
            foreach (var item in biConditionModels)
            {
                AddCondition(item);
            }
        }

        public void SetCondition(List<BIConditionModel> conditions)
        {
            ConditionGroup.Conditions = conditions;
        }

        public void AddFilter(BIConditionModel biConditionModel)
        {
            FilterConditions[0].Conditions.Add(biConditionModel);
        }
    }

    public class BIRequestWithOtherData<T> : BIRequest
    {
        /// <summary>
        /// 附加数据
        /// </summary>
        public T OtherData { get; set; }
    }

    public class BISelectedGroupsModel
    {
        public long? Category { get; set; }
        public string Code { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
        public IEnumerable<object> Values { get; set; }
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
    #endregion

    #region BI2.0
    public class BIRequestV2 : RequestModel
    {
        public BIRequestV2()
        {
        }
        public BIRequestV2(long mallId, string apiId, string startDate, string endDate)
        {
            MallId = mallId;
            APIId = apiId;
            Injection = new Dictionary<string, object>();
            Injection.Add("timeRanges", new[] { new { start = startDate, end = endDate } });
        }
        public long MallId { get; set; }
        public string APIId { get; set; }
        public Dictionary<string, object> Injection { get; set; }
    }
    #endregion
}
