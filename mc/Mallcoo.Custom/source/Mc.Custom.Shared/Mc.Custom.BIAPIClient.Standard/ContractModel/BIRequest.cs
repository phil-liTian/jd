using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel
{


    public class BaseBIRequest //: RequestModel
    {
        [JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string Url { get; set; }
        [JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string Action { get; set; }
        public long ProjectId { get; set; }
        [JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string APIKey { get; set; }
        [JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string APIType { get; set; }
        public string APIId { get; set; }
        public string StartDate
        {
            get { return StartDateTime.ToString("yyyy-MM-dd"); }
            set
            {
                if (DateTime.TryParse(value, out DateTime _dateTime))
                {
                    StartDateTime = _dateTime;
                }
            }
        }
        [JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public DateTime StartDateTime { get; set; }
        public string EndDate
        {
            get { return EndDateTime.ToString("yyyy-MM-dd"); }
            set
            {
                if (DateTime.TryParse(value, out DateTime _dateTime))
                {
                    EndDateTime = _dateTime;
                }
            }
        }
        [JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public DateTime EndDateTime { get; set; }
        public List<BISelectedGroupsModel> SelectedGroups { get; set; }
        public BIConditionGroupModel ConditionGroup { get; set; }
        public List<BIFilterConditionModel> FilterConditions { get; set; }
        public bool HasBIWebData { get; set; } = false;
        public string ContrastType { get; set; } = "nocontrast";
        [JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public long MallID { get; set; }
        /// <summary>
        /// BI版本
        /// </summary>
        [JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string Version { get; set; }
        #region SPLBI
        [JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string APPID { get; set; }
        [JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string BISecret { get; set; }
        [JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string BIIV { get; set; }
        [JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public Dictionary<string, string> RequestHeader { get; set; }
        #endregion

        #region 排序+分页
        public BIPaging paging { get; set; }
        #endregion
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
    [Serializable]
    public class BIRequest : BaseBIRequest
    {
        private int PageIndex = 0;
        private int PageSize = 0;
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

        /// <summary>
        /// 增加分组字段
        /// </summary>
        /// <param name="bISelectedGroupsModel"></param>
        public void AddSelectedGroup(BISelectedGroupsModel bISelectedGroupsModel)
        {
            if (SelectedGroups != null)
            {
                SelectedGroups.Add(bISelectedGroupsModel);
            }
        }
        /// <summary>
        /// 添加过滤条件
        /// </summary>
        /// <param name="biConditionModel"></param>
        public void AddCondition(BIConditionModel biConditionModel)
        {
            if (!string.IsNullOrEmpty(biConditionModel.Code))
            {
                ConditionGroup.Conditions.Add(biConditionModel);
            }
        }
        /// <summary>
        /// 添加过滤条件
        /// </summary>
        /// <param name="biConditionModels"></param>
        public void AddConditions(IEnumerable<BIConditionModel> biConditionModels)
        {
            foreach (var item in biConditionModels)
            {
                AddCondition(item);
            }
        }
        /// <summary>
        /// 直接设置过滤条件
        /// </summary>
        /// <param name="conditions"></param>
        public void SetCondition(List<BIConditionModel> conditions)
        {
            ConditionGroup.Conditions = conditions;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="biConditionModel"></param>
        public void AddFilter(BIConditionModel biConditionModel)
        {
            FilterConditions[0].Conditions.Add(biConditionModel);
        }

        /// <summary>
        /// 页码，从1开始
        /// </summary>
        /// <param name="pageIndex"></param>
        public void SetPageIndex(int pageIndex)
        {
            PageIndex = pageIndex;
            ChangePage();
        }
        public void SetPageSize(int pageSize)
        {
            PageSize = pageSize;
            ChangePage();
        }
        public void ChangePage(string alias = "", string direction = "asc")
        {
            int startIndex = (PageIndex - 1) * PageSize + 1;
            int endIndex = startIndex + PageSize - 1;
            SetPageRange(startIndex, endIndex, alias, direction);
        }
        public void SetPageRange(int startIndex, int endIndex, string alias = "", string direction = "asc")
        {
            if (paging == null)
            {
                paging = new BIPaging()
                {
                    mode = "TOP_RANGE",
                };
            }
            if (startIndex < 1)
            {
                startIndex = 1;
            }
            if (endIndex < 1)
            {
                endIndex = 1;
            }
            paging.alias = alias;
            paging.direction = direction;
            paging.value = new[] { startIndex.ToString(), endIndex.ToString() };
        }

        /// <summary>
        /// 设置排序字段
        /// </summary>
        /// <param name="alias"></param>
        public void SetSortAlias(string alias)
        {
            if (paging != null)
            {
                paging.alias = alias;
            }
        }

        /// <summary>
        /// 使用分页功能
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="alias"></param>
        /// <param name="direction"></param>
        public void UsePage(int pageIndex = 1, int pageSize = 10, string alias = "", string direction = "asc")
        {
            PageSize = pageSize;
            PageIndex = pageIndex;
            ChangePage(alias, direction);
        }

        public BIRequest Clone()
        {
            return new BIRequest()
            {
                Action = Action,
                APIId = APIId,
                APIKey = APIKey,
                APIType = APIType,
                ContrastType = ContrastType,
                StartDate = StartDate,
                EndDate = EndDate,
                HasBIWebData = HasBIWebData,
                ProjectId = ProjectId,
                MallID = MallID,
                Url = Url,
                APPID = APPID,
                BISecret = BISecret,
                BIIV = BIIV,
                Version = Version,
                SelectedGroups = SelectedGroups.Select(o => new BISelectedGroupsModel
                {
                    Category = o.Category,
                    Code = o.Code,
                    Type = o.Type,
                    Value = o.Value,
                    Values = o.Values.Select(v => v).ToList(),
                }).ToList(),
                ConditionGroup = new BIConditionGroupModel()
                {
                    Conditions = ConditionGroup.Conditions.Select(o => new BIConditionModel
                    {
                        Operator = o.Operator,
                        Code = o.Code,
                        Type = o.Type,
                        Values = o.Values.Select(v => v).ToList(),
                    }).ToList(),
                },
                FilterConditions = FilterConditions.Select(o => new BIFilterConditionModel
                {
                    Code = o.Code,
                    Conditions = o.Conditions.Select(v => new BIConditionModel
                    {
                        Operator = v.Operator,
                        Code = v.Code,
                        Type = v.Type,
                        Values = v.Values.Select(v2 => v2).ToList(),
                    }).ToList(),
                }).ToList(),
            };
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
        public string Operator { get; set; } = "and";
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
        public string Operator { get; set; } = "in";
        public string Type { get; set; }
        public IEnumerable<string> Values { get; set; }
    }

    public class BIFilterConditionModel
    {
        public string Code { get; set; }
        public List<BIConditionModel> Conditions { get; set; }
    }

    public class BIPaging
    {
        public string top { get; set; } = "";
        /// <summary>
        /// 顺序 asc/desc
        /// </summary>
        public string direction { get; set; }
        /// <summary>
        /// 排序字段 - 基于返回字段名
        /// </summary>
        public string alias { get; set; }
        /// <summary>
        /// top类型 TOP:返回条数,TOP_RANGE:索引范围
        /// </summary>
        public string mode { get; set; }
        /// <summary>
        /// TOP_RANGE:[2]闭区间起始索引
        /// </summary>
        public IEnumerable<string> value { get; set; }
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
    #region BI1.0
    public class BIAPIRequest
    {
        public string Action { get; set; }
        public long ProjectId { get; set; }
        public string APIId { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public List<BISelectedGroupsModel> SelectedGroups { get; set; }
        public BIConditionGroupModel ConditionGroup { get; set; }
        public List<BIFilterConditionModel> FilterConditions { get; set; }
        public bool HasBIWebData { get; set; } = false;
        public string ContrastType { get; set; } = "nocontrast";
        /// <summary>
        /// BI版本
        /// </summary>
        public int Version { get; set; }
        public BIAPIRequest()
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

    #region 私有化BI
    public class SPLBIAPIV2Request
    {
        public long projectId { get; set; }
        public string apiId { get; set; }
        public string startDate { get; set; }
        public string endDate { get; set; }
        /// <summary>
        /// 分组
        /// </summary>
        public List<BISelectedGroupsModel> SelectedGroups { get; set; }
        /// <summary>
        /// 筛选条件
        /// </summary>
        public BIConditionGroupModel ConditionGroup { get; set; }
        /// <summary>
        /// 模板分析专用筛选条件
        /// </summary>
        public List<BIFilterConditionModel> FilterConditions { get; set; }
        public SPLBIAPIV2Request()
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
        public class BIConditionGroupModel
        {
            public List<BIConditionModel> Conditions { get; set; }
            public BIConditionGroupModel()
            {
                Conditions = new List<BIConditionModel>();
            }
        }
        public class BIFilterConditionModel
        {
            public string Code { get; set; }
            public List<BIConditionModel> Conditions { get; set; }
        }
        public class BIConditionModel
        {
            public string Code { get; set; }
            /// <summary>
            /// in(包含),contains(包含 模糊搜索),equals(等于)
            /// </summary>
            public string Operator { get; set; } = "in";
            public IEnumerable<string> Values { get; set; }
        }
    }
    #endregion
}
