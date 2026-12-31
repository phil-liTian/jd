using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Report
{
    public static class BIHelperServiceExtensions
    {
        public static BIAPIClient.ContractModel.BIRequest Clone(this BIAPIClient.ContractModel.BIRequest item)
        {
            var res = Newtonsoft.Json.JsonConvert.DeserializeObject<BIAPIClient.ContractModel.BIRequest>(Newtonsoft.Json.JsonConvert.SerializeObject(item));
            res.MallID = item.MallID;
            res.Url = item.Url;
            res.Action = item.Action;
            res.APIKey = item.APIKey;
            res.APIType = item.APIType;
            return res;
        }
    }
    public class BIHelperService
    {
        public class BaseBIRequest : RequestModel, ISearchKey
        {
            public long MallID { get; set; }
            public string StartDate { get; set; }
            public string EndDate { get; set; }

            public string GetSearchKey()
            {
                return $"mid:{MallID}";
            }
        }
        public class BaseBIVSRequest : BaseBIRequest
        {
            public string VsStartDate { get; set; }
            public string VsEndDate { get; set; }
        }
        public class BaseBIVSResponseData<T>
        {
            public T Now { get; set; }
            public T VS { get; set; }
        }
        public interface IBaseBITableItem
        {
            string GetDayDim();
            DateTime GetDayDimDateTime();
        }
        public interface IBaseBITableItemV2
        {
            string GetTimeDim();
            DateTime GetTimeDimDateTime();
        }
        public class BaseBITableItem : IBaseBITableItem
        {
            /// <summary>
            /// 分组时间
            /// </summary>
            public string day_dim { get; set; }

            public string GetDayDim()
            {
                return day_dim;
            }
            public DateTime GetDayDimDateTime()
            {
                if (DateTime.TryParse(GetDayDim(), out DateTime _dateTime))
                {
                    return _dateTime;
                }
                return DateTime.MinValue;
            }
        }

        public class BaseBITableItemV2 : IBaseBITableItemV2
        {
            /// <summary>
            /// 分组时间
            /// </summary>
            public string time_dim { get; set; }

            public string GetTimeDim()
            {
                return time_dim;
            }
            public DateTime GetTimeDimDateTime()
            {
                if (DateTime.TryParse(GetTimeDim(), out DateTime _dateTime))
                {
                    return _dateTime;
                }
                return DateTime.MinValue;
            }
        }
        public class BaseBIResponseData<T>
        {
            public List<T> Items { get; set; }
        }
        public async Task<BaseBIResponseData<T>> GetBIDatas<T>(string apiKey, BaseBIRequest request, Action<Mc.Custom.BIAPIClient.ContractModel.BIRequest> options = null) where T : class, new()
        {
            var biRequest = await BIService.GetBIRequest(request.MallID, apiKey);

            biRequest.StartDate = request.StartDate;//.ToString("yyyy-MM-dd");
            biRequest.EndDate = request.EndDate;//.ToString("yyyy-MM-dd");

            if (options != null)
            {
                options(biRequest);
            }

            var biResponse = await BIService.BIAPI_New<T>(biRequest);

            var res = new BaseBIResponseData<T>();
            res.Items = biResponse ?? new List<T>();
            if (typeof(IBaseBITableItem).IsAssignableFrom(typeof(T)))
            {
                res.Items = res.Items.OrderBy(o => ((IBaseBITableItem)o).GetDayDim()).ToList();
            }
            return res;
        }
        public async Task<BaseBIVSResponseData<List<T>>> GetBIVSDatas<T>(string apiKey, BaseBIVSRequest request, Action<Mc.Custom.BIAPIClient.ContractModel.BIRequest> options = null, Func<List<T>, T> listSum = null) where T : class, new()
        {
            var biRequest = await BIService.GetBIRequest(request.MallID, apiKey);

            var biRequestVS = biRequest.Clone();

            biRequest.StartDate = request.StartDate;//.ToString("yyyy-MM-dd");
            biRequest.EndDate = request.EndDate;//.ToString("yyyy-MM-dd");
            biRequestVS.StartDate = request.VsStartDate;//.ToString("yyyy-MM-dd");
            biRequestVS.EndDate = request.VsEndDate;//.ToString("yyyy-MM-dd");

            if (options != null)
            {
                options(biRequest);
                options(biRequestVS);
            }

            var tasks = new List<Task>();
            var biResponse = BIService.BIAPI_New<T>(biRequest);
            tasks.Add(biResponse);
            Task<List<T>> biResponseVS = null;
            if (!string.IsNullOrWhiteSpace(request.VsStartDate))//if (request.VsStartDate.Year > 2000)
            {
                biResponseVS = BIService.BIAPI_New<T>(biRequestVS);
                tasks.Add(biResponseVS);
            }
            await Task.WhenAll(tasks);

            var res = new BaseBIVSResponseData<List<T>>();
            res.Now = biResponse?.Result ?? new List<T>();
            res.VS = biResponseVS?.Result ?? new List<T>();
            if (typeof(IBaseBITableItem).IsAssignableFrom(typeof(T)))
            {
                res.Now = res.Now.OrderBy(o => ((IBaseBITableItem)o).GetDayDim()).ToList();
                res.VS = res.VS.OrderBy(o => ((IBaseBITableItem)o).GetDayDim()).ToList();
            }
            return res;
        }
        public async Task<T> GetBIData<T>(string apiKey, BaseBIVSRequest request, Action<Mc.Custom.BIAPIClient.ContractModel.BIRequest> options = null) where T : class, new()
        {
            var res = await GetBIDatas<T>(apiKey, request, options: options);
            return res.Items.FirstOrDefault() ?? new T();
        }
        public async Task<BaseBIVSResponseData<T>> GetBIVSData<T>(string apiKey, BaseBIVSRequest request, Action<Mc.Custom.BIAPIClient.ContractModel.BIRequest> options = null) where T : class, new()
        {
            var res = await GetBIVSDatas<T>(apiKey, request, options: options);
            return new BaseBIVSResponseData<T>
            {
                Now = res.Now.FirstOrDefault() ?? new T(),
                VS = res.VS.FirstOrDefault() ?? new T(),
            };
        }
        public async Task<T> GetBIDataSingelElement<T>(string apiKey, BaseBIVSRequest request, Action<Mc.Custom.BIAPIClient.ContractModel.BIRequest> options = null)
        {
            var res = default(T);
            var resData = await GetBIData<Dictionary<string, T>>(apiKey, request, options: options);
            if (resData != null && resData.Count > 0)
            {
                res = resData.First().Value;
            }
            return res;
        }
        public async Task<BaseBIVSResponseData<T>> GetBIVSDataSingelElement<T>(string apiKey, BaseBIVSRequest request, Action<Mc.Custom.BIAPIClient.ContractModel.BIRequest> options = null)
        {
            var res = new BaseBIVSResponseData<T>();
            var resData = await GetBIVSData<Dictionary<string, T>>(apiKey, request, options: options);
            if (resData.Now != null && resData.Now.Count > 0)
            {
                res.Now = resData.Now.First().Value;
            }
            if (resData.VS != null && resData.VS.Count > 0)
            {
                res.VS = resData.VS.First().Value;
            }
            return res;
        }
    }
}
