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
        public async static Task<List<TResponseItemModel>> GetBIAPITable<TResponseItemModel>(BIRequest request)
            where TResponseItemModel : class
        {
            switch (request.APIType)
            {
                case "Attribute":
                    var biAttributeResponse = await APIClient.GetInstance.BIAPI<BIAttributeResponse<TResponseItemModel>, BIRequest>(request);
                    if (biAttributeResponse == null)
                    {
                        return new List<TResponseItemModel>();
                    }
                    return biAttributeResponse.table;
                case "Event":
                default:
                    var biResponse = await APIClient.GetInstance.BIAPI<BIResponse<TResponseItemModel>, BIRequest>(request);
                    if (biResponse == null)
                    {
                        return new List<TResponseItemModel>();
                    }
                    return biResponse.table.current.Result;
            }
        }

        public static BIRequestV2 ConvertToV2(this BaseBIRequest bIRequest)
        {
            return new BIRequestV2(bIRequest.MallID, bIRequest.APIId, bIRequest.StartDate, bIRequest.EndDate);
        }

        public static BaseBIRequest SetTime(this BaseBIRequest bIRequest, DateTime startDate, DateTime? endDate = null)
        {
            bIRequest.StartDate = startDate.ToString("yyyy-MM-dd");
            if (endDate.HasValue)
            {
                bIRequest.EndDate = endDate.Value.ToString("yyyy-MM-dd");
            }
            else
            {
                bIRequest.EndDate = startDate.ToString("yyyy-MM-dd");
            }
            return bIRequest;
        }

        public static T Clone<T>(this T t) where T : class
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(Newtonsoft.Json.JsonConvert.SerializeObject(t));
        }
    }
}
