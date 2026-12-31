using Mc.Custom.BIAPIClient.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient
{
    public static class Common
    {
        const string SignSecret = "4i8Rj&<DuP~,p'o{KM+Nfks>Z`mnO1VE";

        #region 接口类型
        public const string Segment = "Segment";
        public const string SegmentV2 = "SegmentV2";
        public const string Attribute = "Attribute";
        public const string AttributeV2 = "AttributeV2";
        public const string Event = "Event";
        public const string EventV2 = "EventV2";
        public const string Template = "Template";
        public const string TemplateV2 = "TemplateV2";
        public const string Scatter = "Scatter";
        public const string ScatterV2 = "ScatterV2";
        public const string SPLBIEvent = "SPLBIEvent";
        public const string SPLBITemplate = "SPLBITemplate";
        public const string SPLBIScatter = "SPLBIScatter";
        public const string SPLBIAttribute = "SPLBIAttribute";
        public const string SPLBIScatterV2 = "SPLBIScatterV2";
        #endregion

        public static SPLBIAPIV2Request ToSPLBIAPIV2Request(this BIRequest request)
        {
            return new SPLBIAPIV2Request()
            {
                projectId = request.ProjectId,
                apiId = request.APIId,
                startDate = request.StartDate,
                endDate = request.EndDate,
                SelectedGroups = request.SelectedGroups?.Select(o => new BISelectedGroupsModel
                {
                    Code = o.Code,
                    Category = o.Category,
                    Type = o.Type,
                    Value = o.Value,
                    Values = o.Values?.ToList(),
                }).ToList(),
                ConditionGroup = new SPLBIAPIV2Request.BIConditionGroupModel()
                {
                    Conditions = request.ConditionGroup?.Conditions?.Select(o => new SPLBIAPIV2Request.BIConditionModel()
                    {
                        Code = o.Code,
                        Operator = o.Operator,
                        Values = o.Values?.ToList(),
                    }).ToList()
                },
                FilterConditions = request.FilterConditions?.Select(o => new SPLBIAPIV2Request.BIFilterConditionModel()
                {
                    Code = o.Code,
                    Conditions = o.Conditions?.Select(p => new SPLBIAPIV2Request.BIConditionModel()
                    {
                        Code = p.Code,
                        Operator = p.Operator,
                        Values = p.Values?.ToList(),
                    }).ToList()
                }).ToList(),
            };
        }

        public static BIRequestV2 ConvertToV2(this BaseBIRequest bIRequest)
        {
            return new BIRequestV2(bIRequest.MallID, bIRequest.APIId, bIRequest.StartDate, bIRequest.EndDate);
        }

        public static string DevelopAPISign(string jsonRequest)
        {
            return ApiEncryptSvc.SHAEncrypt(SignSecret, jsonRequest);
        }
        public static string DevelopAPISign(object request)
        {
            var jsonRequest = APIClient.GetInstance.JsonConvert.Serialize(request);
            return ApiEncryptSvc.SHAEncrypt(SignSecret, jsonRequest);
        }
    }
}
