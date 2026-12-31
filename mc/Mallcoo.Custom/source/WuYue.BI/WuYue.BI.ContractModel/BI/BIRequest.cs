using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WuYue.BI.ContractModel.MP;

namespace WuYue.BI.ContractModel.BI
{
    public class BIRequest : RequestModel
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
        public bool HasBIWebData { get; set; } = false;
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
        public virtual void loadForBIAPIRequest(MP.BaseBIAPIRequest request)
        {
            StartDate = request.StartDate;
            EndDate = request.EndDate;
            if (SelectedGroups != null && !string.IsNullOrWhiteSpace(request.DateType))
            {
                SelectedGroups[0].Value = request.DateType;
            }
            //商场
            if (request.MallIDs != null && request.MallIDs.Count > 0 && request.MallIDs[0] > 0)
            {
                FilterConditions[0].Conditions.Add(new BIConditionModel()
                {
                    Code = "mallid",
                    Operator = "in",
                    Values = request.MallIDs.Select(o => o + "")
                });
            }
        }

        /// <summary>
        /// 增加过滤条件
        /// </summary>
        /// <param name="conditionModel"></param>
        public virtual void AddFilterCondition(BIConditionModel conditionModel)
        {
            FilterConditions[0].Conditions.Add(conditionModel);
        }

        /// <summary>
        /// 更改请求的时间分组类型
        /// </summary>
        /// <param name="dateType"></param>
        public virtual void ChangeDateType(string dateType)
        {
            if (string.IsNullOrWhiteSpace(dateType))
            {
                return;
            }
            if (SelectedGroups == null)
            {
                SelectedGroups = new List<BISelectedGroupsModel>();
            }
            var sel = SelectedGroups.FirstOrDefault(o => o.Code == "eventTime");
            if (sel == null)
            {
                SelectedGroups.Add(new BISelectedGroupsModel()
                {
                    Category = 3,
                    Code = "eventTime",
                    Type = "date",
                    Value = dateType,
                });
            }
            else
            {
                sel.Value = dateType;
            }
        }

        /// <summary>
        /// 利用Json.NET克隆
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        public T Clone<T>(T entity)
        {
            string _t = JsonConvert.SerializeObject(entity);
            return JsonConvert.DeserializeObject<T>(_t);
        }
    }

    public class BIPageRequest : BIRequest
    {
        public int PageSize { get; set; }
        public int PageNum { get; set; }
        public override void loadForBIAPIRequest(BaseBIAPIRequest request)
        {
            base.loadForBIAPIRequest(request);
            PageSize = request.PageSize;
            PageNum = request.PageIndex;
        }
    }

    public class BIByMallRequest : BIRequest
    {
        public override void loadForBIAPIRequest(BaseBIAPIRequest request)
        {
            base.loadForBIAPIRequest(request);
            var _request = request as BIAPIByMallRequest;
            {
                if (_request.IsGroupByMall == true)
                {
                    SelectedGroups.Add(new BISelectedGroupsModel()
                    {
                        Code = "mallname",
                        Type = "string"
                    });
                }
            }
        }
    }

    public class BISelectedGroupsModel
    {
        public long Category { get; set; }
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
        public string Type { get; set; }
        public string Operator { get; set; }
        public IEnumerable<string> Values { get; set; }
    }

    public class BIFilterConditionModel
    {
        public string Code { get; set; }
        public List<BIConditionModel> Conditions { get; set; }
    }
}
